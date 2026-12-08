using CSharpFunctionalExtensions;
using PetFamily.Domain.Enums;
using PetFamily.Domain.Shared;
using PetFamily.Domain.ValueObjects;

namespace PetFamily.Domain;

public sealed class Volunteer : Entity<Guid>
{
    private readonly List<SocialNetwork> _socialNetworks;
    private readonly List<Requisite> _requisites;
    private readonly List<Pet> _pets; // [W3] на этапе W2 не заполняется

    //public new Guid Id { get; private set; }
    public FullName FullName { get; private set; }
    public Email Email { get; private set; }             
    public int ExperienceYears { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public PhoneNumber PhoneNumber { get; private set; }     
    public IReadOnlyCollection<SocialNetwork> SocialNetworks => _socialNetworks.AsReadOnly();
    public IReadOnlyCollection<Requisite> Requisite => _requisites.AsReadOnly();
    public IReadOnlyCollection<Pet> Pets => _pets.AsReadOnly(); // [W3]
    
    public bool IsDeleted { get; private set; }
    public DateTime? DeletionDate { get; set; }


    private Volunteer(
        Guid id,
        FullName fullName,
        Email email,
        int experienceYears,
        string? description,
        PhoneNumber phoneNumber,
        IEnumerable<Requisite>? requisites = null,
        IEnumerable<SocialNetwork>? socialNetworks = null)
        : base(id)
    {
        Id = id;
        FullName = fullName;
        Email = email;
        ExperienceYears = experienceYears;
        Description = description;
        PhoneNumber = phoneNumber;
        _requisites = requisites?.ToList() ?? new List<Requisite>();
        _socialNetworks = socialNetworks?.ToList() ?? new List<SocialNetwork>();
        _pets = new List<Pet>(); // [W3]
    }

    public static Result<Volunteer, Error> Create(
        Guid id,
        FullName fullName,
        Email email,
        int experienceYears,
        string? description,
        PhoneNumber phoneNumber,
        IEnumerable<Requisite>? requisites = null,
        IEnumerable<SocialNetwork>? socialNetworks = null)
    {
        if (id == Guid.Empty)
            return Error.Validation("value.is.invalid", "Id не может быть пустым");

        if (experienceYears < 0)
            return Error.Validation("value.is.invalid", "Id и опыт работы не могут быть отрицательными");

        if (fullName is null || email is null || phoneNumber is null || requisites is null)
            return Error.Validation("value.is.required", "ФИО, email, телефон и реквизиты обязательны для заполнения");

        return new Volunteer(
            id,
            fullName,
            email,
            experienceYears,
            description,
            phoneNumber,
            requisites,
            socialNetworks);
    }
    //для EF
    private Volunteer() { }

/*
 public void AddSocialNetwork(SocialNetwork socialNetwork) => _socialNetworks.Add(socialNetwork);
public void AddRequisites(Requisites requisites) => _requisites.Add(requisites);
public void AddPet(Pet pet) => _pets.Add(pet);

public int GetFoundHomePetsCount(IReadOnlyCollection<Pet> pets)
    => pets.Count(p => p.HelpStatus == HelpStatus.FoundHome);

// которые ищут дом в данный момент
public int GetSearchingForHomePetsCount(IReadOnlyCollection<Pet> pets)
    => pets.Count(p => p.HelpStatus == HelpStatus.SearchingForHome);

// которые сейчас на лечении.

public int GetUnderTreatmentPetsCount(IReadOnlyCollection<Pet> pets)
    => pets.Count(p => p.HealthInfo.Status == HealthStatus.UnderTreatment);
*/


public UnitResult<Error> UpdateMainInfo(FullName fullName, Email email, PhoneNumber phone,
    string description, int experienceYears)
{
    if (experienceYears < 0)
        return Error.Validation("experience.is.invalid", "Опыт не может быть отрицательным");
    if (string.IsNullOrWhiteSpace(description))
        return Error.Validation("description.is.required", "Описание обязательно");

    FullName = fullName; Email = email; PhoneNumber = phone;
    Description = description.Trim(); ExperienceYears = experienceYears;
    return UnitResult.Success<Error>();
}

public UnitResult<Error> UpdateSocialNetworks(IEnumerable<SocialNetwork> socialNetworks)
{
    if (IsDeleted)
        return Error.Conflict("volunteer.is.deleted", "Нельзя обновить удаленного волонтера");

    var socialNetworksList = socialNetworks.ToList();
    if (socialNetworksList.Any(sn => sn is null))
        return Error.Validation("socialNetworks.is.invalid", "Элемент списка соцсетей не может быть null");

    _socialNetworks.Clear();
    _socialNetworks.AddRange(socialNetworksList);

    return UnitResult.Success<Error>();
}

public UnitResult<Error> UpdateRequisites(IEnumerable<Requisite> requisites)
{ 
    if (IsDeleted)
        return Error.Conflict("volunteer.is.deleted", "Нельзя обновить удаленного волонтера");
    
    if (requisites is null)
        return Error.Validation("requisites.is.invalid", "Список ответов не может быть null");
        
    List<Requisite> requisitesList = requisites.ToList();
    if (requisitesList.Any(sn => sn is null))
        return Error.Validation("requisites.is.invalid", "Элемент списка ответов не может быть null");

    _requisites.Clear();
    _requisites.AddRange(requisitesList);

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
    IsDeleted = false;
    DeletionDate = null;
    return UnitResult.Success<Error>();
}
}