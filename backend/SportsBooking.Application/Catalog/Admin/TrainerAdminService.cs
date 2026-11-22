using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Catalog.Admin;

public interface ITrainerAdminService
{
    Task<TrainerDetailsDto> CreateAsync(TrainerRequest request, CancellationToken cancellationToken = default);
    Task<TrainerDetailsDto> UpdateAsync(Guid id, TrainerRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public class TrainerAdminService(
    IRepository<Trainer> trainers,
    IRepository<SportType> sportTypes,
    IUnitOfWork unitOfWork,
    ICatalogQueries queries) : ITrainerAdminService
{
    public async Task<TrainerDetailsDto> CreateAsync(TrainerRequest request, CancellationToken cancellationToken = default)
    {
        await ReferenceGuard.EnsureExistsAsync(sportTypes, request.SportTypeId, nameof(request.SportTypeId), cancellationToken);
        var trainer = new Trainer(request.SportTypeId, request.FullName, request.ExperienceYears, request.Bio, request.PhotoUrl);
        await trainers.AddAsync(trainer, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetTrainerAsync(trainer.Id, true, cancellationToken);
    }

    public async Task<TrainerDetailsDto> UpdateAsync(Guid id, TrainerRequest request, CancellationToken cancellationToken = default)
    {
        var trainer = await ReferenceGuard.FindAsync(trainers, id, cancellationToken);
        await ReferenceGuard.EnsureExistsAsync(sportTypes, request.SportTypeId, nameof(request.SportTypeId), cancellationToken);
        trainer.Update(request.SportTypeId, request.FullName, request.ExperienceYears, request.Bio, request.PhotoUrl);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetTrainerAsync(id, true, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var trainer = await ReferenceGuard.FindAsync(trainers, id, cancellationToken);
        trainers.Remove(trainer);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
