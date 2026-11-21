using System.Linq.Expressions;
using SportsBooking.Application.Catalog;
using SportsBooking.Domain.Entities;

namespace SportsBooking.Infrastructure.Queries;

internal static class CatalogProjections
{
    public static readonly Expression<Func<SportType, SportTypeDto>> SportType =
        s => new SportTypeDto(s.Id, s.Name, s.Description);

    public static readonly Expression<Func<SportCenter, SportCenterDto>> SportCenter =
        c => new SportCenterDto(c.Id, c.Name, c.City, c.Address, c.Phone, c.Description, c.Halls.Count(h => h.IsActive));

    public static readonly Expression<Func<Hall, HallDto>> Hall =
        h => new HallDto(
            h.Id,
            h.Name,
            h.Type,
            h.Capacity,
            h.PricePerHour,
            h.Description,
            h.PhotoUrl,
            h.IsActive,
            h.SportTypeId,
            h.SportType!.Name,
            h.SportCenterId,
            h.SportCenter!.Name,
            h.SportCenter.City,
            h.SportCenter.Address);

    public static readonly Expression<Func<Trainer, TrainerDto>> Trainer =
        t => new TrainerDto(
            t.Id,
            t.FullName,
            t.ExperienceYears,
            t.Bio,
            t.PhotoUrl,
            t.SportTypeId,
            t.SportType!.Name,
            t.Sections.Count(s => s.IsActive));

    public static Expression<Func<Section, SectionDto>> Section(DateTime now) =>
        s => new SectionDto(
            s.Id,
            s.Name,
            s.Description,
            s.Level,
            s.AgeCategory,
            s.MaxParticipants,
            s.PricePerVisit,
            s.IsActive,
            s.SportTypeId,
            s.SportType!.Name,
            s.HallId,
            s.Hall!.Name,
            s.Hall.SportCenterId,
            s.Hall.SportCenter!.Name,
            s.TrainerId,
            s.Trainer != null ? s.Trainer.FullName : null,
            s.TimeSlots.Where(t => t.StartsAt > now).OrderBy(t => t.StartsAt).Select(t => (DateTime?)t.StartsAt).FirstOrDefault());

    public static readonly Expression<Func<TimeSlot, TimeSlotDto>> TimeSlot =
        t => new TimeSlotDto(
            t.Id,
            t.StartsAt,
            t.EndsAt,
            t.SectionId == null ? Domain.Enums.BookingType.Hall : Domain.Enums.BookingType.Section,
            t.Price,
            t.Capacity,
            t.BookedCount,
            t.Capacity - t.BookedCount,
            t.HallId,
            t.Hall!.Name,
            t.Hall.Type,
            t.Hall.SportCenterId,
            t.Hall.SportCenter!.Name,
            t.Section != null ? t.Section.SportTypeId : t.Hall.SportTypeId,
            t.Section != null ? t.Section.SportType!.Name : t.Hall.SportType!.Name,
            t.SectionId,
            t.Section != null ? t.Section.Name : null,
            t.Section != null && t.Section.Trainer != null ? t.Section.Trainer.FullName : null);
}
