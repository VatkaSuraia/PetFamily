using System.Runtime.InteropServices.JavaScript;
using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using PetFamily.Domain;
using PetFamily.Domain.Shared;

namespace PetFamily.infrastructure;

public class VolunteerRepository(ApplicationDbContext db) : IVolunteerRepository
{
    public async Task AddAsync(Volunteer volunteer, CancellationToken ct = default)
    {
        db.Volunteers.Add(volunteer);
        await db.SaveChangesAsync(ct);
    }

    public Task<Volunteer?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => db.Volunteers.FirstOrDefaultAsync(v => v.Id == id, ct);
    
    public Task<Volunteer?> GetByIdIncludingDeletedAsync(Guid id, CancellationToken ct = default)
        => db.Volunteers.IgnoreQueryFilters().FirstOrDefaultAsync(v => v.Id == id, ct);
    
    public async Task<UnitResult<Error>> UpdateAsync(Volunteer volunteer, CancellationToken ct = default)
    {
        try
        {
            await db.SaveChangesAsync(ct);
            return UnitResult.Success<Error>();
        }
        catch (DbUpdateConcurrencyException)
        {
           return UnitResult.Failure(
               Error.Conflict(
                   "volunteer.concurrency.conflict",
               "Данные волонтёра уже изменены другим запросом")
               );
        }
    }
}   