using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Catalog.Admin;

public interface ISportTypeAdminService
{
    Task<SportTypeDto> CreateAsync(SportTypeRequest request, CancellationToken cancellationToken = default);
    Task<SportTypeDto> UpdateAsync(Guid id, SportTypeRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public class SportTypeAdminService(
    IRepository<SportType> sportTypes,
    IRepository<Hall> halls,
    IRepository<Trainer> trainers,
    IRepository<Section> sections,
    IUnitOfWork unitOfWork,
    ICatalogQueries queries) : ISportTypeAdminService
{
    public async Task<SportTypeDto> CreateAsync(SportTypeRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureUniqueNameAsync(request.Name, null, cancellationToken);
        var sportType = new SportType(request.Name, request.Description);
        await sportTypes.AddAsync(sportType, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetSportTypeAsync(sportType.Id, cancellationToken);
    }

    public async Task<SportTypeDto> UpdateAsync(Guid id, SportTypeRequest request, CancellationToken cancellationToken = default)
    {
        var sportType = await ReferenceGuard.FindAsync(sportTypes, id, cancellationToken);
        await EnsureUniqueNameAsync(request.Name, id, cancellationToken);
        sportType.Update(request.Name, request.Description);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetSportTypeAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var sportType = await ReferenceGuard.FindAsync(sportTypes, id, cancellationToken);

        if (await halls.ExistsAsync(h => h.SportTypeId == id, cancellationToken)
            || await trainers.ExistsAsync(t => t.SportTypeId == id, cancellationToken)
            || await sections.ExistsAsync(s => s.SportTypeId == id, cancellationToken))
        {
            throw new ConflictException("The sport type is used by halls, trainers or sections.");
        }

        sportTypes.Remove(sportType);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureUniqueNameAsync(string name, Guid? exceptId, CancellationToken cancellationToken)
    {
        var trimmed = name.Trim();

        if (await sportTypes.ExistsAsync(s => s.Name == trimmed && s.Id != exceptId, cancellationToken))
        {
            throw new ConflictException($"Sport type '{trimmed}' already exists.");
        }
    }
}
