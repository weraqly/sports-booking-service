using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Application.Catalog.Admin;

public interface ISectionAdminService
{
    Task<SectionDetailsDto> CreateAsync(SectionRequest request, CancellationToken cancellationToken = default);
    Task<SectionDetailsDto> UpdateAsync(Guid id, SectionRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public class SectionAdminService(
    IRepository<Section> sections,
    IRepository<SportType> sportTypes,
    IRepository<Hall> halls,
    IRepository<Trainer> trainers,
    ITimeSlotRepository timeSlots,
    IUnitOfWork unitOfWork,
    ICatalogQueries queries) : ISectionAdminService
{
    public async Task<SectionDetailsDto> CreateAsync(SectionRequest request, CancellationToken cancellationToken = default)
    {
        await ValidateReferencesAsync(request, cancellationToken);

        var section = new Section(
            request.SportTypeId,
            request.HallId,
            request.TrainerId,
            request.Name,
            request.Level,
            request.AgeCategory,
            request.MaxParticipants,
            request.PricePerVisit,
            request.Description);

        if (!request.IsActive)
        {
            section.Deactivate();
        }

        await sections.AddAsync(section, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetSectionAsync(section.Id, true, cancellationToken);
    }

    public async Task<SectionDetailsDto> UpdateAsync(Guid id, SectionRequest request, CancellationToken cancellationToken = default)
    {
        var section = await ReferenceGuard.FindAsync(sections, id, cancellationToken);
        await ValidateReferencesAsync(request, cancellationToken);

        if (section.HallId != request.HallId && await timeSlots.ExistsAsync(t => t.SectionId == id, cancellationToken))
        {
            throw new ConflictException("The hall cannot be changed while the section has a schedule.");
        }

        section.Update(
            request.SportTypeId,
            request.HallId,
            request.TrainerId,
            request.Name,
            request.Level,
            request.AgeCategory,
            request.MaxParticipants,
            request.PricePerVisit,
            request.Description);

        if (request.IsActive)
        {
            section.Activate();
        }
        else
        {
            section.Deactivate();
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await queries.GetSectionAsync(id, true, cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var section = await ReferenceGuard.FindAsync(sections, id, cancellationToken);

        if (await timeSlots.ExistsAsync(t => t.SectionId == id, cancellationToken))
        {
            throw new ConflictException("The section has a schedule. Deactivate it instead.");
        }

        sections.Remove(section);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task ValidateReferencesAsync(SectionRequest request, CancellationToken cancellationToken)
    {
        await ReferenceGuard.EnsureExistsAsync(sportTypes, request.SportTypeId, nameof(request.SportTypeId), cancellationToken);
        await ReferenceGuard.EnsureExistsAsync(halls, request.HallId, nameof(request.HallId), cancellationToken);

        if (request.TrainerId is { } trainerId)
        {
            await ReferenceGuard.EnsureExistsAsync(trainers, trainerId, nameof(request.TrainerId), cancellationToken);
        }
    }
}
