using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Catalog.Admin;

public interface ISportCenterAdminService
{
    Task<SportCenterDetailsDto> CreateAsync(SportCenterRequest request, CancellationToken cancellationToken = default);
    Task<SportCenterDetailsDto> UpdateAsync(Guid id, SportCenterRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public class SportCenterAdminService(
    IRepository<SportCenter> centers,
    IRepository<Hall> halls,
    IUnitOfWork unitOfWork,
    ICatalogQueries queries) : ISportCenterAdminService
{
    public async Task<SportCenterDetailsDto> CreateAsync(SportCenterRequest request, CancellationToken cancellationToken = default)
    {
        var center = new SportCenter(request.Name, request.City, request.Address, request.Phone, request.Description);
        await centers.AddAsync(center, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetCenterAsync(center.Id, true, cancellationToken);
    }

    public async Task<SportCenterDetailsDto> UpdateAsync(Guid id, SportCenterRequest request, CancellationToken cancellationToken = default)
    {
        var center = await ReferenceGuard.FindAsync(centers, id, cancellationToken);
        center.Update(request.Name, request.City, request.Address, request.Phone, request.Description);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetCenterAsync(id, true, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var center = await ReferenceGuard.FindAsync(centers, id, cancellationToken);

        if (await halls.ExistsAsync(h => h.SportCenterId == id, cancellationToken))
        {
            throw new ConflictException("Delete or move the halls of this center first.");
        }

        centers.Remove(center);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
