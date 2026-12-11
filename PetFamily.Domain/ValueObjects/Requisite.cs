using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain.ValueObjects;


public sealed class Requisite : ValueObject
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

        return Result.Success<Requisite, Error>(new Requisite());
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Name;
        yield return Description;
    }
}