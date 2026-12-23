using System.Collections.ObjectModel;
using CSharpFunctionalExtensions;
using PetFamily.Domain.Enums;
using PetFamily.Domain.Shared;
using PetFamily.Domain.ValueObjects;

namespace PetFamily.Domain;

public sealed class Volunteer : Entity<Guid>, ISoftDeletable
{
    private readonly List<SocialNetwork> _socialNetworks = [];
    private readonly List<Requisite> _requisites = [];

    //public new Guid id { get; private set; }
    public FullName FullName { get; private set; }
    public Email Email { get; private set; }             
    public int ExperienceYears { get; private set; }
    public string Description { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; }     
    public ReadOnlyCollection<SocialNetwork> SocialNetworks => _socialNetworks.AsReadOnly();
    public ReadOnlyCollection<Requisite> Requisites => _requisites.AsReadOnly();
    
    public bool IsDeleted { get; private set; }
    public DateTime? DeletionDate { get; private set; }


    private Volunteer(
        Guid id,
        FullName fullName,
        Email email,
        int experienceYears,
        string? description,
        PhoneNumber phoneNumber,
        List<Requisite>? requisites = null,
        List<SocialNetwork>? socialNetworks = null)
        : base(id)
    {
        FullName = fullName;
        Email = email;
        ExperienceYears = experienceYears;
        Description = description ?? string.Empty;
        PhoneNumber = phoneNumber;
        _requisites = requisites ?? [];
        _socialNetworks = socialNetworks ?? [];
    }

    public static Result<Volunteer, Error> Create(
        Guid id,
        FullName fullName,
        Email email,
        int experienceYears,
        string? description,
        PhoneNumber phoneNumber,
        IEnumerable<Requisite>? requisites,
        IEnumerable<SocialNetwork>? socialNetworks
        )
    {
        if (id == Guid.Empty)
            return Error.Validation("value.is.invalid", "Id не может быть пустым");
        
        if(description is null)
            description =  string.Empty;
        
        string trimmedDescription = description?.Trim() ?? string.Empty;
        if (trimmedDescription.Length > Constants.MaxDescriptionLength)
            return Error.Validation("description.is.invalid", $"Описание не должно превышать {Constants.MaxDescriptionLength} символов");
        
        
        var requisiteList = new List<Requisite>();
        if (requisites is not null)
            requisiteList = HelperRequisites(requisites);
        
        
        List<SocialNetwork> socialNetworksList = new List<SocialNetwork>();
        if (socialNetworks is not null) 
            socialNetworksList = HelperSocialNetworks(socialNetworks);
        

        if (experienceYears < 0 || experienceYears > Constants.MaxExperienceYearsLength)
            return Error.Validation("experience.is.invalid", $"Опыт не может быть отрицательным или больше {Constants.MaxExperienceYearsLength}");

        if (fullName is null)
            return Error.Validation("fullName.is.required", "ФИО обязательно для заполнения");

        if (email is null)
            return Error.Validation("email.is.required", "Email обязателен для заполнения");

        if (phoneNumber is null)
            return Error.Validation("phoneNumber.is.required", "Телефон обязателен для заполнения");


        return new Volunteer(
            id,
            fullName,
            email,
            experienceYears,
            description?.Trim() ?? string.Empty,
            phoneNumber,
            requisiteList,
            socialNetworksList);
    }
    
    //для EF
    private Volunteer() { }
    
    private static List<SocialNetwork> HelperSocialNetworks(IEnumerable<SocialNetwork> socialNetworks)
    {
        var socialNetworksList = (socialNetworks ?? [])
            .Where(sn => sn is not null)
            .Distinct()
            .ToList();

        return socialNetworksList;
    }
        
    private static List<Requisite> HelperRequisites(IEnumerable<Requisite> requisites)
    {
        var requisiteList = (requisites ?? [])
            .Where(sn => sn is not null)
            .Distinct()
            .ToList();

        return requisiteList;
    }
    
    
public UnitResult<Error> UpdateMainInfo(FullName fullName, Email email, PhoneNumber phone,
    string? description, int experienceYears)
{
    if (IsDeleted)
        return Error.Conflict("volunteer.is.deleted", "Нельзя обновить удаленного волонтера");
    
    if (experienceYears < 0 || experienceYears > Constants.MaxExperienceYearsLength)
        return Error.Validation("experience.is.invalid", $"Опыт не может быть отрицательным или больше {Constants.MaxExperienceYearsLength}");
    
    var trimmedDescription = description?.Trim() ?? string.Empty;
    if (trimmedDescription.Length > Constants.MaxDescriptionLength)
        return Error.Validation("description.is.invalid", $"Описание не должно превышать {Constants.MaxDescriptionLength} символов");
    
    if (fullName is null || email is null || phone is null)
        return Error.Validation("value.is.required", "ФИО, email, телефон обязательны для заполнения");

    FullName = fullName; Email = email; PhoneNumber = phone;
    Description = trimmedDescription; ExperienceYears = experienceYears;
    return UnitResult.Success<Error>();
}

public UnitResult<Error> UpdateSocialNetworks(IEnumerable<SocialNetwork>? socialNetworks)
{
    if (IsDeleted)
        return Error.Conflict("volunteer.is.deleted", "Нельзя обновить удаленного волонтера");
        
    List<SocialNetwork> socialNetworksList = new List<SocialNetwork>();
    if (socialNetworks is not null) 
        socialNetworksList = HelperSocialNetworks(socialNetworks);
    
    
    _socialNetworks.Clear();
    _socialNetworks.AddRange(socialNetworksList);

    return UnitResult.Success<Error>();
}

public UnitResult<Error> UpdateRequisites(IEnumerable<Requisite>? requisites)
{ 
    if (IsDeleted)
        return Error.Conflict("volunteer.is.deleted", "Нельзя обновить удаленного волонтера");
  
    var requisiteList = new List<Requisite>();
    if (requisites is not null)
        requisiteList = HelperRequisites(requisites);

    _requisites.Clear();
    _requisites.AddRange(requisiteList);

    return UnitResult.Success<Error>();
}

public UnitResult<Error> Delete()
{ 
    if (IsDeleted)
        return Error.Conflict("volunteer.is.deleted", "Валонтер уже удален");
    
    IsDeleted = true;
    DeletionDate = DateTime.UtcNow;
    return UnitResult.Success<Error>();
}

public UnitResult<Error> Restore()
{
    if (!IsDeleted)
        return Error.Conflict("volunteer.not.deleted", "Волонтер не был удален");
    
    IsDeleted = false;
    DeletionDate = null;
    return UnitResult.Success<Error>();
}
}