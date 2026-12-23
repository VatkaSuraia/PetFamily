using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain.ValueObjects;


public sealed record Requisite
{
    private Requisite() { }
    
    public string Name { get; }
    public string Description { get; }

    private Requisite(string name, string description)
    {
        Name = name;
        Description = description;
    }
    
    public static Result<Requisite, Error> Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description))
            return Error.Validation("requisite.is.invalid", "Название и описание реквизитов обязательны");
        
        var trimName  = name.Trim();
        var trimDescription = description.Trim();
        
        if (trimName.Length > Constants.MaxNameLength)
            return Result.Failure<Requisite, Error>(Error.Validation("requisite.is.invalid", $"Название не может быть длинее {Constants.MaxNameLength} символов"));
        
        if (trimDescription.Length > Constants.MaxDescriptionLength)
            return Result.Failure<Requisite, Error>(Error.Validation("requisite.is.invalid", $"Описание не может быть длинее {Constants.MaxDescriptionLength} символов"));

        return Result.Success<Requisite, Error>(new Requisite(trimName, trimDescription));
    }
}