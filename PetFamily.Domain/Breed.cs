using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain;

public sealed class Breed : Entity<Guid>
{
    // Конструктор для EF Core
    private Breed() { }
    
    public string Name { get; private set;}

    private Breed(Guid id, string name) : base(id)
    {
        Name = name;
    }
    
    public static Result<Breed, Error> Create(Guid id, string Name)
    {
        if (id == Guid.Empty)
            return Error.Validation("value.is.invalid", "Id породы не может быть пустым");

        if (string.IsNullOrWhiteSpace(Name))
            return Error.Validation("value.is.invalid", "Название породы не может быть пустым");

        var trimName = Name.Trim();

        if (trimName.Length > Constants.MaxNameLength)
            return Error.Validation("value.is.invalid",
                $"Название породы должно быть не более {Constants.MaxNameLength} символов");

        return new Breed(id, trimName);
    }
}