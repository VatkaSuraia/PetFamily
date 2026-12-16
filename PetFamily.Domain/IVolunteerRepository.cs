namespace PetFamily.Domain;

public interface IVolunteerRepository
{
    Task AddAsync(Volunteer volunteer, CancellationToken ct = default);
    Task<Volunteer?> GetByIdAsync(Guid id, CancellationToken ct = default);
    
    Task UpdateAsync(Volunteer volunteer, CancellationToken ct = default);
    
    Task<Volunteer?> GetByIdIncludingDeletedAsync(Guid id, CancellationToken ct = default);
    
    /*Task HardDeleteAsync(Volunteer volunteer, CancellationToken ct = default);*/
}