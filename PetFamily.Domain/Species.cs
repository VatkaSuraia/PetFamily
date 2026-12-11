using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;
using PetFamily.Domain.ValueObjects;

namespace PetFamily.Domain;

public sealed class Species : Entity<Guid>
{
    // Конструктор для EF Core
    private Species() { }
    
    public string SpeciesName { get; private set;}

    private List<Breed> _breeds { get; } = [];
    //Это факту лист для публичного чтения
    public IReadOnlyList<Breed> Breeds => _breeds.AsReadOnly();
    
    private Species(Guid id, string speciesName) : base(id)
    {
        SpeciesName = speciesName;
    }
    
    public static Result<Species, Error> Create(Guid id, string speciesName)
    {
        if (id == Guid.Empty || string.IsNullOrWhiteSpace(speciesName))
            return Error.Validation("value.is.invalid", "Id и название вида не могут быть пустыми");
        
        var trimmedName = speciesName.Trim();
        
        if (trimmedName.Length > Constants.MaxNameLength)
            return Error.Validation("value.is.invalid", $"Название вида должно быть не более {Constants.MaxNameLength} символов");

        return new Species(id, trimmedName);
    }
    
    public UnitResult<Error> AddBreed(Breed breed)
    {
        if (breed is null)
            return Error.Validation("breed.is.null", "Порода не может быть пустой");

        if (_breeds.Any(b => b.Id == breed.Id || string.Equals(b.Name, breed.Name, StringComparison.OrdinalIgnoreCase)))
            return Error.Conflict("breed.already.exists", "Такая порода уже существует");
        
        _breeds.Add(breed);

        return UnitResult.Success<Error>();
    }
}