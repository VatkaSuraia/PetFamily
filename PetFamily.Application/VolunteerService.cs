using Contracts;
using CSharpFunctionalExtensions;
using PetFamily.Domain;
using PetFamily.Domain.Shared;
using PetFamily.Domain.ValueObjects;
using Result = CSharpFunctionalExtensions.Result;

namespace PetFamily.Application;

public class VolunteerService(IVolunteerRepository repository, IVolunteerReadRepository reads)
{
    public async Task<Result<Guid, Error>> CreateAsync(CreateVolunteerCommand command, CancellationToken ct = default)
    {
        if (command.Request is null)
            return Error.Validation("request.is.required", "Запрос не может быть пустым");
        
        var r = command.Request;

        var fullNameResult = FullName.Create(r.FirstName, r.LastName, r.MiddleName);
        if (fullNameResult.IsFailure)
            return fullNameResult.Error;

        var emailResult = Email.Create(r.Email);
        if (emailResult.IsFailure)
            return emailResult.Error;

        var phoneNumberResult = PhoneNumber.Create(r.PhoneNumber);
        if (phoneNumberResult.IsFailure)
            return phoneNumberResult.Error;
        
        var socials = new List<SocialNetwork>();
        var uniqueSocialNetworks = new HashSet<SocialNetwork>();
        foreach (var s in r.SocialNetworks ?? [])
        {
            if (s is null)
                return Error.Validation("socialNetworks.is.invalid", 
                    "Элемент списка соцсетей не может быть null");

            var socialResult = SocialNetwork.Create(s.Name, s.Link);
            if (socialResult.IsFailure)
                return socialResult.Error;

            if (!uniqueSocialNetworks.Add(socialResult.Value))
                return Error.Validation("socialNetworks.is.invalid",
                    "Каждый элемент списка соцсетей должен быть уникальным");

            socials.Add(socialResult.Value);
        }

        var requisite = new List<Requisite>();
        var uniqueRequisites = new HashSet<Requisite>();
        foreach (var req in r.Requisite ?? [])
        {
            if (req is null)
                return Error.Validation("requisites.is.invalid", "Элемент списка реквизитов не может быть null");

            var requisiteResult = Requisite.Create(req.Name, req.Description);
            if (requisiteResult.IsFailure)
                return requisiteResult.Error;

            if (!uniqueRequisites.Add(requisiteResult.Value))
                return Error.Validation("requisites.is.invalid", "Каждый элемент списка реквизитов должен быть уникальным");

            requisite.Add(requisiteResult.Value);
        }
        
        
        var volunteer = Volunteer.Create(
            Guid.NewGuid(),
            fullNameResult.Value,
            emailResult.Value,
            r.ExperienceYears,
            r.Description,
            phoneNumberResult.Value,
            requisite,
            socials);
        if (volunteer.IsFailure) return volunteer.Error;

        await repository.AddAsync(volunteer.Value, ct);
        return volunteer.Value.Id;
    }

    public async Task<Result<VolunteerDto, Error>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var v = await repository.GetByIdAsync(id, ct);
        if (v is null) return Error.NotFound(code: "volunteer.not.found", message: "Волонтёр не найден");

        return new VolunteerDto(v.Id,
            v.FullName.FirstName, v.FullName.LastName, v.FullName.MiddleName,
            v.Email.Value, v.PhoneNumber.Value,
            v.ExperienceYears, v.Description,
            v.SocialNetworks.Select(s => new SocialNetworkDto(s.Name, s.Link)).ToList(),
            v.Requisite.Select(x => new RequisiteDto(x.Name, x.Description)).ToList());
    }
    
    public async Task<Result<PagedResponse<VolunteerDto>, Error>> GetPagedAsync(
        int page, int pageSize, CancellationToken ct = default)
    {
        if (page < 1)
            return Error.Validation(code: "page.invalid", message: "page должен быть >= 1");
        if (pageSize is < 1 or > 100)
            return Error.Validation(code: "page.size.invalid", message: "pageSize должен быть от 1 до 100");

        return await reads.GetPagedAsync(page, pageSize, ct);
    }
    
    public async Task<UnitResult<Error>> UpdateMainInfoAsync(UpdateMainInfoCommand command, CancellationToken ct = default)
    {
        if (command.Request is null)
            return Error.Validation("request.is.required", "Запрос не может быть пустым");
        if (command.VolunteerId.Equals(Guid.Empty))
            return Error.Failure("volunteerId.failure", "Id валонтера не существует");
        
        
        var r = command.Request;
        
        var fullNameResult = FullName.Create(r.FirstName, r.LastName, r.MiddleName);
        if (fullNameResult.IsFailure)
            return fullNameResult.Error;

        var emailResult = Email.Create(r.Email);
        if (emailResult.IsFailure)
            return emailResult.Error;

        var phoneNumberResult = PhoneNumber.Create(r.PhoneNumber);
        if (phoneNumberResult.IsFailure)
            return phoneNumberResult.Error;
        
        var volunteer = await repository.GetByIdAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");

        var result = volunteer.UpdateMainInfo(fullNameResult.Value, emailResult.Value, phoneNumberResult.Value, r.Description, r.ExperienceYears);
        if (result.IsFailure) return result;

        await repository.UpdateAsync(volunteer, ct);
        return UnitResult.Success<Error>();
    }


    public async Task<UnitResult<Error>> UpdateSocialNetworksAsync(UpdateSocialNetworksCommand command, CancellationToken ct = default)
    {
        if (command.Request is null)
            return Error.Validation("request.is.required", "Запрос не может быть пустым");
        if (command.VolunteerId == Guid.Empty)
            return Error.Validation("volunteerId.is.invalid", "Id волонтера не может быть пустым");

        var socials = new List<SocialNetwork>();
        var uniqueSocials = new HashSet<SocialNetwork>();

        
        foreach (var dto in command.Request.SocialNetworks ?? [])
        {
            if (dto is null)
                return Error.Validation("socialNetworks.is.invalid", "Элемент списка соцсетей не может быть null");

            var socialResult = SocialNetwork.Create(dto.Name, dto.Link);
            if (socialResult.IsFailure)
                return socialResult.Error;

            if (!uniqueSocials.Add(socialResult.Value))
                return Error.Validation("socialNetworks.is.invalid", "Каждый элемент списка соцсетей должен быть уникальным");

            socials.Add(socialResult.Value);
        }

        var volunteer = await repository.GetByIdAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");

        var result = volunteer.UpdateSocialNetworks(socials);
        if (result.IsFailure)
            return result.Error;

        await repository.UpdateAsync(volunteer, ct);
        return UnitResult.Success<Error>();
    }
    
    public async Task<UnitResult<Error>> UpdateRequisiteAsync(UpdateRequisiteCommand command, CancellationToken ct = default)
    {
        if (command.Request is null)
            return Error.Validation("request.is.required", "Запрос не может быть пустым");
        if (command.VolunteerId == Guid.Empty)
            return Error.Validation("volunteerId.is.invalid", "Id волонтера не может быть пустым");

        var requisites = new List<Requisite>();
        var uniqueRequisites = new HashSet<Requisite>();

        
        foreach (var dto in command.Request.Requisite ?? [])
        {
            if (dto is null)
                return Error.Validation("requisites.is.invalid", "Элемент списка реквизитов не может быть null");

            var requisiteResult = Requisite.Create(dto.Name, dto.Description);
            if (requisiteResult.IsFailure)
                return requisiteResult.Error;

            if (!uniqueRequisites.Add(requisiteResult.Value))
                return Error.Validation("requisites.is.invalid", "Каждый элемент списка реквизитов должен быть уникальным");

            requisites.Add(requisiteResult.Value);
        }

        var volunteer = await repository.GetByIdAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");

        var result = volunteer.UpdateRequisite(requisites);
        if (result.IsFailure)
            return result.Error;

        await repository.UpdateAsync(volunteer, ct);
        return UnitResult.Success<Error>();
    }
    
    public async Task<UnitResult<Error>> SoftDeleteAsync(DeleteVolunteerCommand command, CancellationToken ct = default)
    {
        if (command.VolunteerId == Guid.Empty)
            return Error.Validation("volunteerId.is.required", "Id не может быть пустым");
        
        var volunteer = await repository.GetByIdAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");

        var result = volunteer.Delete();
        if (result.IsFailure)
            return result;

        await repository.UpdateAsync(volunteer, ct);
        return UnitResult.Success<Error>();
    }
    
    /*public async Task<UnitResult<Error>> HardDeleteAsync(HardDeleteVolunteerCommand command, CancellationToken ct = default)
    {
        // включая удалённых: hard delete — это в т.ч. очистка soft-deleted записей
        var volunteer = await repository.GetByIdIncludingDeletedAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");

        await repository.HardDeleteAsync(volunteer, ct);
        return UnitResult.Success<Error>();
    }*/

    public async Task<UnitResult<Error>> RestoreAsync(RestoreVolunteerCommand command, CancellationToken ct = default)
    {
        var volunteer = await repository.GetByIdIncludingDeletedAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");
        
        if (!volunteer.IsDeleted)
            return UnitResult.Success<Error>();

        var result = volunteer.Restore();   // метод в домене просто меняет состояние а данные те же
        if (result.IsFailure) return result;

        await repository.UpdateAsync(volunteer, ct);
        return UnitResult.Success<Error>();
    }
}