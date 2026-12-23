using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain.ValueObjects;

public sealed record SpeciesBreed
{
    private SpeciesBreed() { }
    
    public Guid SpeciesId { get; }
    public Guid BreedId { get; }

    private SpeciesBreed(Guid speciesId, Guid breedId)
    {
        SpeciesId = speciesId;
        BreedId = breedId;
    }
    
    public static Result<SpeciesBreed, Error> Create(Guid speciesId, Guid breedId)
    {
        if (speciesId == Guid.Empty || breedId == Guid.Empty)
            return Error.Validation("species.breed.invalid", "Id вида и породы не могут быть пустыми");

        return Result.Success<SpeciesBreed, Error>(new SpeciesBreed(speciesId, breedId));
    }
}