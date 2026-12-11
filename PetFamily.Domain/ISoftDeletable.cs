using CSharpFunctionalExtensions;
using PetFamily.Domain.Shared;

namespace PetFamily.Domain;

public interface ISoftDeletable
{
    bool IsDeleted { get; }
    
    DateTime? DeletionDate { get; }

    UnitResult<Error> Delete();
    
    UnitResult<Error> Restore();
}