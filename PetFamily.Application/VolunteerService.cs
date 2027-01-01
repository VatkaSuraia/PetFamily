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

        var socialsResult = MapCollection(r.SocialNetworks, dto => SocialNetwork.Create(dto.Name, dto.Link));
        if (socialsResult.IsFailure)
            return socialsResult.Error;

        var requisitesResult = MapCollection(r.Requisites, dto => Requisite.Create(dto.Name, dto.Description));
        if (requisitesResult.IsFailure)
            return requisitesResult.Error;
        
        var volunteer = Volunteer.Create(
            Guid.NewGuid(),
            fullNameResult.Value,
            emailResult.Value,
            r.ExperienceYears,
            r.Description,
            phoneNumberResult.Value,
            requisitesResult.Value,
            socialsResult.Value);
        if (volunteer.IsFailure) return volunteer.Error;

        await repository.AddAsync(volunteer.Value, ct);
        return volunteer.Value.Id;
    }

    public async Task<Result<VolunteerDto, Error>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var v = await reads.GetByIdAsync(id, ct);
        if (v is null) return Error.NotFound(code: "volunteer.not.found", message: "Волонтёр не найден");

        return new VolunteerDto(v.Id,
            v.FirstName, v.LastName, v.MiddleName,
            v.Email, v.PhoneNumber,
            v.ExperienceYears, v.Description,
            v.SocialNetworks.Select(s => new SocialNetworkDto(s.Name, s.Link)).ToList(),
            v.Requisites.Select(x => new RequisiteDto(x.Name, x.Description)).ToList());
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
            return Error.Validation("volunteerId.is.required", "Id не может быть пустым");
        
        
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

        var updateResult = await repository.UpdateAsync(volunteer, ct);
        if (updateResult.IsFailure)
            return updateResult;
        return UnitResult.Success<Error>();
    }


    public async Task<UnitResult<Error>> UpdateSocialNetworksAsync(UpdateSocialNetworksCommand command, CancellationToken ct = default)
    {
        if (command.Request is null)
            return Error.Validation("request.is.required", "Запрос не может быть пустым");
        if (command.VolunteerId == Guid.Empty)
            return Error.Validation("volunteerId.is.required", "Id не может быть пустым");

        var socials = new List<SocialNetwork>();
        var uniqueSocials = new HashSet<SocialNetwork>();

        var socialNetworkResult = MapCollection(command.Request.SocialNetworks, dto => SocialNetwork.Create(dto.Name, dto.Link));
        if (socialNetworkResult.IsFailure)
            return socialNetworkResult.Error;

        var volunteer = await repository.GetByIdAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");

        var result = volunteer.UpdateSocialNetworks(socialNetworkResult.Value);
        if (result.IsFailure)
            return result.Error;

        var updateResult = await repository.UpdateAsync(volunteer, ct);
        if (updateResult.IsFailure)
            return updateResult;
        return UnitResult.Success<Error>();
    }
    
    public async Task<UnitResult<Error>> UpdateRequisiteAsync(UpdateRequisiteCommand command, CancellationToken ct = default)
    {
        if (command.Request is null)
            return Error.Validation("request.is.required", "Запрос не может быть пустым");
        if (command.VolunteerId == Guid.Empty)
            return Error.Validation("volunteerId.is.invalid", "Id волонтера не может быть пустым");

        var requisitesResult = MapCollection(command.Request.Requisites, dto => Requisite.Create(dto.Name, dto.Description));
        if (requisitesResult.IsFailure)
            return requisitesResult.Error;

        var volunteer = await repository.GetByIdAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");

        var result = volunteer.UpdateRequisites(requisitesResult.Value);
        if (result.IsFailure)
            return result.Error;

        var updateResult = await repository.UpdateAsync(volunteer, ct);
        if (updateResult.IsFailure)
            return updateResult;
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

        var updateResult = await repository.UpdateAsync(volunteer, ct);
        if(updateResult.IsFailure)
            return updateResult;
        return UnitResult.Success<Error>();
    }
    

    public async Task<UnitResult<Error>> RestoreAsync(RestoreVolunteerCommand command, CancellationToken ct = default)
    {
        var volunteer = await repository.GetByIdIncludingDeletedAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Валонтёр не найден");
        
        if (!volunteer.IsDeleted)
            return UnitResult.Success<Error>();

        var result = volunteer.Restore();   // метод в домене просто меняет состояние а данные те же
        if (result.IsFailure) return result;

        var updateResult = await repository.UpdateAsync(volunteer, ct);
        if(updateResult.IsFailure)
            return updateResult;
        return UnitResult.Success<Error>();
    }
    
    private static Result<List<TValue>, Error> MapCollection<TDto, TValue>(
        IEnumerable<TDto>? items,
        Func<TDto, Result<TValue, Error>> factory)
    {
        var list = new List<TValue>();
        var uniqueItems = new HashSet<TValue>();

        foreach (var dto in items ?? [])
        {
            if (dto is null)
                return Error.Validation("value.is.invalid", "Элемент списка не может быть null");

            var result = factory(dto);
            if (result.IsFailure)
                return result.Error;

            if (!uniqueItems.Add(result.Value))
                return Error.Validation("value.is.invalid", "Каждый элемент списка должен быть уникальным");

            list.Add(result.Value);
        }

        return list;
    }
}