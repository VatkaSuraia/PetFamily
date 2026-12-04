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
        var r = command.Request;

        var fullName = new FullName(r.FirstName, r.LastName, r.MiddleName, out var fnResult);
        if (fnResult.IsFailure) return fnResult.Error;
        var email = new Email(r.Email, out var eResult);
        if (eResult.IsFailure) return eResult.Error;
        var phone = new PhoneNumber(r.PhoneNumber, out var pResult);
        if (pResult.IsFailure) return pResult.Error;

        var socials = new List<SocialNetwork>();
        foreach (var s in r.SocialNetworks ?? [])
        {
            var social = new SocialNetwork(s.Name, s.Url, out var socialResult);
            if (socialResult.IsFailure) return socialResult.Error;
            socials.Add(social);
        }

        var requisites = new List<Requisites>();
        foreach (var x in r.Requisites ?? [])
        {
            var requisite = new Requisites(x.Name, x.Value, out var reqResult);
            if (reqResult.IsFailure) return reqResult.Error;
            requisites.Add(requisite);
        }
        
        
        var volunteer = Volunteer.Create(
            Guid.NewGuid(),
            fullName,
            email,
            r.ExperienceYears,
            r.Description,
            phone,
            requisites,
            socials);
        if (volunteer.IsFailure) return volunteer.Error;

        await repository.AddAsync(volunteer.Value, ct);
        return volunteer.Value.Id;
    }

    public async Task<Result<VolunteerResponse, Error>> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var v = await repository.GetByIdAsync(id, ct);
        if (v is null) return Error.NotFound(code: "volunteer.not_found", message: "Волонтёр не найден");

        return new VolunteerResponse(v.Id,
            v.FullName.FirstName, v.FullName.LastName, v.FullName.MiddleName,
            v.Email.Value, v.PhoneNumber.Value,
            v.ExperienceYears, v.Description,
            v.SocialNetworks.Select(s => new SocialNetworkDto(s.Name, s.Link)).ToList(),
            v.Requisites.Select(x => new RequisitesDto(x.Name, x.Description)).ToList());
    }
    
    public async Task<Result<PagedResponse<VolunteerDto>, Error>> GetPagedAsync(
        int page, int pageSize, CancellationToken ct = default)
    {
        if (page < 1)
            return Error.Validation(code: "page.invalid", message: "page должен быть >= 1");
        if (pageSize is < 1 or > 100)
            return Error.Validation(code: "page_size.invalid", message: "pageSize должен быть от 1 до 100");

        return await reads.GetPagedAsync(page, pageSize, ct);
    }

    private static CSharpFunctionalExtensions.Result<List<TVo>> MapList<TDto, TVo>(IEnumerable<TDto>? items, Func<TDto, CSharpFunctionalExtensions.Result<TVo>> create)
    {
        var list = new List<TVo>();
        foreach (var item in items ?? [])
        {
            var result = create(item);
            if (result.IsFailure) return Result.Failure<List<TVo>>(result.Error!);
            list.Add(result.Value);
        }
        return Result.Success(list);
    }
    
    private static readonly Error NotFound = Error.NotFound("volunteer.not_found", "Волонтёр не найден");

    
    public async Task<UnitResult<Error>> UpdateMainInfoAsync(UpdateMainInfoCommand command, CancellationToken ct = default)
    {
        var volunteer = await repository.GetByIdAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");

        var r = command.Request;
        var fullName = new FullName(r.FirstName, r.LastName, r.MiddleName,  out var fullNameResult);
        if (fullNameResult.IsFailure) return fullNameResult;
        var email = new Email(r.Email, out var emailResult);
        if (emailResult.IsFailure) return emailResult;
        var phone = new PhoneNumber(r.PhoneNumber, out var phoneResult);
        if (phoneResult.IsFailure) return phoneResult;

        var result = volunteer.UpdateMainInfo(fullName, email, phone, r.Description, r.ExperienceYears);
        if (result.IsFailure) return result;

        await repository.UpdateAsync(volunteer, ct);
        return UnitResult.Success<Error>();
    }


    public async Task<UnitResult<Error>> UpdateSocialNetworksAsync(UpdateSocialNetworksCommand command, CancellationToken ct = default)
    {
        var volunteer = await repository.GetByIdAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");
        
        var socials = new List<SocialNetwork>();
        foreach (var dto in command.Request.SocialNetworks ?? [])
        {
            var social = new SocialNetwork(dto.Name, dto.Url, out var socialResult);
            if (socialResult.IsFailure) return socialResult;
            socials.Add(social);
        }

        var result = volunteer.UpdateSocialNetworks(socials);
        if (result.IsFailure) return result;

        await repository.UpdateAsync(volunteer, ct);
        return UnitResult.Success<Error>();
    }
    
    public async Task<UnitResult<Error>> UpdateRequisitesAsync(UpdateRequisitesCommand command, CancellationToken ct = default)
    {
        var volunteer = await repository.GetByIdAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");
        
        var socials = new List<Requisites>();
        foreach (var dto in command.Request.Requisites ?? [])
        {
            var requisites = new Requisites(dto.Name, dto.Value, out var requisitesResult);
            if (requisitesResult.IsFailure) return requisitesResult;
            socials.Add(requisites);
        }

        var result = volunteer.UpdateRequisites(socials);
        if (result.IsFailure) return result;

        await repository.UpdateAsync(volunteer, ct);
        return UnitResult.Success<Error>();
    }
    
    public async Task<UnitResult<Error>> SoftDeleteAsync(DeleteVolunteerCommand command, CancellationToken ct = default)
    {
        var volunteer = await repository.GetByIdAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");

        var result = volunteer.Delete();
        if (result.IsFailure) return result;

        await repository.UpdateAsync(volunteer, ct);
        return UnitResult.Success<Error>();
    }
    
    public async Task<UnitResult<Error>> HardDeleteAsync(HardDeleteVolunteerCommand command, CancellationToken ct = default)
    {
        // включая удалённых: hard delete — это в т.ч. очистка soft-deleted записей
        var volunteer = await repository.GetByIdIncludingDeletedAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");

        await repository.HardDeleteAsync(volunteer, ct);
        return UnitResult.Success<Error>();
    }

    public async Task<UnitResult<Error>> RestoreAsync(RestoreVolunteerCommand command, CancellationToken ct = default)
    {
        var volunteer = await repository.GetByIdIncludingDeletedAsync(command.VolunteerId, ct);
        if (volunteer is null)
            return Error.NotFound("volunteer.not.found", "Волонтёр не найден");

        var result = volunteer.Restore();   // метод в домене просто меняет состояние а данные те же
        if (result.IsFailure) return result;

        await repository.UpdateAsync(volunteer, ct);
        return UnitResult.Success<Error>();
    }
}