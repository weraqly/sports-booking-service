using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Catalog.Admin;

public interface IHallAdminService
{
    Task<HallDto> CreateAsync(CreateHallRequest request, CancellationToken cancellationToken = default);
    Task<HallDto> UpdateAsync(Guid id, UpdateHallRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public class HallAdminService(
    IRepository<Hall> halls,
    IRepository<SportCenter> centers,
    IRepository<SportType> sportTypes,
    IRepository<Section> sections,
    ITimeSlotRepository timeSlots,
    IUnitOfWork unitOfWork,
    ICatalogQueries queries) : IHallAdminService
{
    public async Task<HallDto> CreateAsync(CreateHallRequest request, CancellationToken cancellationToken = default)
    {
        await ReferenceGuard.EnsureExistsAsync(centers, request.SportCenterId, nameof(request.SportCenterId), cancellationToken);
        await ReferenceGuard.EnsureExistsAsync(sportTypes, request.SportTypeId, nameof(request.SportTypeId), cancellationToken);

        var hall = new Hall(request.SportCenterId, request.SportTypeId, request.Name, request.Type, request.Capacity, request.PricePerHour, request.Description);
        hall.Update(request.SportTypeId, request.Name, request.Type, request.Capacity, request.PricePerHour, request.Description, request.PhotoUrl);

        await halls.AddAsync(hall, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetHallAsync(hall.Id, true, cancellationToken);
    }

    public async Task<HallDto> UpdateAsync(Guid id, UpdateHallRequest request, CancellationToken cancellationToken = default)
    {
        var hall = await ReferenceGuard.FindAsync(halls, id, cancellationToken);
        await ReferenceGuard.EnsureExistsAsync(sportTypes, request.SportTypeId, nameof(request.SportTypeId), cancellationToken);

        hall.Update(request.SportTypeId, request.Name, request.Type, request.Capacity, request.PricePerHour, request.Description, request.PhotoUrl);

        if (request.IsActive)
        {
            hall.Activate();
        }
        else
        {
            hall.Deactivate();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetHallAsync(id, true, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var hall = await ReferenceGuard.FindAsync(halls, id, cancellationToken);

        if (await sections.ExistsAsync(s => s.HallId == id, cancellationToken)
            || await timeSlots.ExistsAsync(t => t.HallId == id, cancellationToken))
        {
            throw new ConflictException("The hall has sections or a schedule. Deactivate it instead.");
        }

        halls.Remove(hall);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
