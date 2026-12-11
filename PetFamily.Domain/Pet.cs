using System.Drawing;
using CSharpFunctionalExtensions;
using PetFamily.Domain.Enums;
using PetFamily.Domain.Shared;
using PetFamily.Domain.ValueObjects;
using Color = PetFamily.Domain.ValueObjects.Color;

namespace PetFamily.Domain;

public sealed class Pet : Entity<Guid>
{ 
    public string Name { get; private set; }               
    public SpeciesBreed SpeciesBreed { get; private set; }             
    public string? Description { get; private set; }      
    public Color Color { get; private set; }         
    public HealthInfo HealthInfo { get; private set; }      
    public Address Address { get; private set; }      
    public Weight Weight { get; private set; }          
    public Height Height { get; private set; }          
    public PhoneNumber OwnerPhoneNumber { get; private set; }    
    public bool IsSterilized { get; private set; }        
    public DateTime BirthDate { get; private set; }         
    public bool IsVaccinated { get; private set; }        
    public HelpStatus HelpStatus { get; private set; } 
    public IReadOnlyList<Requisite> Requisite { get; private set; }      
    public DateTime CreatedAt { get; private set; }  
    
    private Pet(
        Guid id,
        string name,
        SpeciesBreed speciesBreed,
        string? description,
        Color color,
        HealthInfo healthInfo,
        Address address,
        Weight weight,
        Height height,
        PhoneNumber ownerPhoneNumber,
        bool isSterilized,
        DateTime birthDate,
        bool isVaccinated,
        HelpStatus helpStatus,
        List<Requisite> requisite)
        : base(id)
    {
        Id = id;
        Name = name;
        SpeciesBreed = speciesBreed;
        Description = description;
        Color = color;
        HealthInfo = healthInfo;
        Address = address;
        Weight = weight;
        Height = height;
        OwnerPhoneNumber = ownerPhoneNumber;
        IsSterilized = isSterilized;
        BirthDate = birthDate;
        IsVaccinated = isVaccinated;
        HelpStatus = helpStatus;
        Requisite = requisite;
        CreatedAt = DateTime.UtcNow;
    }

    public static Result<Pet, Error> Create(
        Guid id,
        string name,
        SpeciesBreed speciesBreed,
        string? description,
        Breed breed,
        Color color,
        HealthInfo healthInfo,
        Address address,
        Weight weight,
        Height height,
        PhoneNumber ownerPhoneNumber,
        bool isSterilized,
        DateTime birthDate,
        bool isVaccinated,
        HelpStatus helpStatus,
        IEnumerable<Requisite> requisite)
    {
        if (id == Guid.Empty)
            return Error.Validation("value.is.invalid", "Id не может быть пустым");

        if (speciesBreed is null)
            return Error.Validation("speciesBreed.is.required", "Вид и порода питомца обязательны");

        if (color is null)
            return Error.Validation("color.is.required", "Цвет питомца обязателен");

        if (healthInfo is null)
            return Error.Validation("healthInfo.is.required", "Информация о здоровье питомца обязательна");

        if (address is null)
            return Error.Validation("address.is.required", "Адрес питомца обязателен");

        if (weight is null)
            return Error.Validation("weight.is.required", "Вес питомца обязателен");

        if (height is null)
            return Error.Validation("height.is.required", "Рост питомца обязателен");

        if (ownerPhoneNumber is null)
            return Error.Validation("ownerPhone.is.required", "Телефон владельца обязателен");

        if (!Enum.IsDefined(helpStatus))
            return Error.Validation("helpStatus.is.invalid", "Некорректный статус помощи питомцу");

        if (string.IsNullOrWhiteSpace(name))
            return Error.Validation("value.is.invalid", "Имя питомца обязательно");

        var trimmedName = name.Trim();
        if (trimmedName.Length > Constants.MaxNameLength)
            return Error.Validation("value.is.invalid",
                $"Имя питомца должно быть не длиннее {Constants.MaxNameLength} символов");

        var trimmedDescription = description?.Trim() ?? string.Empty;
        if (trimmedDescription.Length > Constants.MaxDescriptionLength)
            return Error.Validation("description.is.invalid",
                $"Описание не должно превышать {Constants.MaxDescriptionLength} символов");

        var utcNow = DateTime.UtcNow;
        if (birthDate == default || birthDate > utcNow)
            return Error.Validation("date.is.invalid", "Дата рождения обязательна и не может быть в будущем");

        if (birthDate < utcNow.AddYears(-Constants.MaxPetAgeYears))
            return Error.Validation("date.is.invalid", $"Питомец не может быть старше {Constants.MaxPetAgeYears} лет");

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
        return new Pet(
            id,
            name,
            speciesBreed,
            trimmedDescription,
            color,
            healthInfo,
            address,
            weight,
            height,
            ownerPhoneNumber,
            isSterilized,
            birthDate,
            isVaccinated,
            helpStatus,
            requisiteList
        );
    }

    // Конструктор без id — для случаев, когда id генерируется позже (опционально)
    private Pet() { }
}