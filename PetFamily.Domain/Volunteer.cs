using CSharpFunctionalExtensions;
using PetFamily.Domain.Enums;
using PetFamily.Domain.Shared;
using PetFamily.Domain.ValueObjects;

namespace PetFamily.Domain;

public sealed class Volunteer : Entity<Guid>, ISoftDeletable
{
    private readonly List<SocialNetwork> _socialNetworks = [];
    private readonly List<Requisite> _requisite = [];
    private readonly List<Pet> _pets = []; // [W3] на этапе W2 не заполняется

    //public new Guid id { get; private set; }
    public FullName FullName { get; private set; }
    public Email Email { get; private set; }             
    public int ExperienceYears { get; private set; }
    public string Description { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; }     
    public IReadOnlyList<SocialNetwork> SocialNetworks => _socialNetworks;
    public IReadOnlyList<Requisite> Requisite => _requisite;
    public IReadOnlyList<Pet> Pets => _pets; // [W3]
    
    public bool IsDeleted { get; private set; }
    public DateTime? DeletionDate { get; private set; }


    private Volunteer(
        Guid id,
        FullName fullName,
        Email email,
        int experienceYears,
        string? description,
        PhoneNumber phoneNumber,
        List<Requisite>? requisite = null,
        List<SocialNetwork>? socialNetworks = null)
        : base(id)
    {
        FullName = fullName;
        Email = email;
        ExperienceYears = experienceYears;
        Description = description ?? string.Empty;
        PhoneNumber = phoneNumber;
        _requisite = requisite ?? [];
        _socialNetworks = socialNetworks ?? [];
        _pets = new List<Pet>(); // [W3]
    }

    public static Result<Volunteer, Error> Create(
        Guid id,
        FullName fullName,
        Email email,
        int experienceYears,
        string? description,
        PhoneNumber phoneNumber,
        IEnumerable<Requisite>? requisite,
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
        if (requisite is not null)
        {
            var uniqueRequisite = new HashSet<Requisite>();
            foreach (var item in requisite)
            {
                if (item is null)
                    return Error.Validation("requisite.is.invalid", "Элементы реквизитов не могут быть null");

                if (!uniqueRequisite.Add(item))
                    return Error.Validation("requisite.is.invalid",
                        "Каждый элемент списка реквизитов должен быть уникальным");

                requisiteList.Add(item);
            }
        }
        
        if (socialNetworks == null)
            socialNetworks = new List<SocialNetwork>();
        
        List<SocialNetwork> socialNetworksList = socialNetworks?.ToList() ?? [];
        
        if (socialNetworksList.Any(sn => sn is null))
            return Error.Validation("socialNetworks.is.invalid", "Элемент списка соцсетей не может быть null");
        
        if(socialNetworks != null)
        {
            var uniqueSocialNetworks = new HashSet<SocialNetwork>();
            foreach (var item in socialNetworks)
            {
                if (!uniqueSocialNetworks.Add(item))
                    return Error.Validation("socialNetworks.is.invalid", "Каждый элемент списка соцсетей должен быть уникальным");
                
                socialNetworksList.Add(item);
            }
        }
        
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
    
    
    if (socialNetworks == null)
        socialNetworks = new List<SocialNetwork>();
        
    List<SocialNetwork> socialNetworksList = socialNetworks?.ToList() ?? [];
        
    if (socialNetworksList.Any(sn => sn is null))
        return Error.Validation("socialNetworks.is.invalid", "Элемент списка соцсетей не может быть null");
        
    if(socialNetworks != null)
    {
        var uniqueSocialNetworks = new HashSet<SocialNetwork>();
        foreach (var item in socialNetworks)
        {
            if (!uniqueSocialNetworks.Add(item))
                return Error.Validation("socialNetworks.is.invalid", "Каждый элемент списка соцсетей должен быть уникальным");
                
            socialNetworksList.Add(item);
        }
    }
    
    
    _socialNetworks.Clear();
    _socialNetworks.AddRange(socialNetworksList);

    return UnitResult.Success<Error>();
}

public UnitResult<Error> UpdateRequisite(IEnumerable<Requisite>? requisite)
{ 
    if (IsDeleted)
        return Error.Conflict("volunteer.is.deleted", "Нельзя обновить удаленного волонтера");
    
    if (requisite == null)
        requisite = new List<Requisite>();
            
    List<Requisite> requisiteList = requisite?.ToList() ?? [];
        
    if (requisiteList.Any(r => r is null))
        return Error.Validation("requisite.is.invalid", "Элемент списка реквизитов не может быть null");
        
    if(requisite != null) 
    {
        var uniqueRequisite = new HashSet<Requisite>();
        foreach (var item in requisite)
        {
            if (!uniqueRequisite.Add(item))
                return Error.Validation("requisite.is.invalid", "Каждый элемент списка реквизитов должен быть уникальным");
                
            requisiteList.Add(item);
        }
    }

    _requisite.Clear();
    _requisite.AddRange(requisiteList);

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