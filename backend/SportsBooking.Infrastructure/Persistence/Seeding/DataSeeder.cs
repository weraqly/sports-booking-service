using Microsoft.EntityFrameworkCore;
using SportsBooking.Domain.Entities;
using SportsBooking.Domain.Enums;

namespace SportsBooking.Infrastructure.Persistence.Seeding;

public static class DataSeeder
{
    private const int ScheduleDays = 14;

    public static async Task SeedAsync(AppDbContext context, DateTime utcNow, CancellationToken cancellationToken = default)
    {
        if (await context.SportTypes.AnyAsync(cancellationToken))
        {
            return;
        }

        var football = new SportType("Футбол", "Командна гра на полі з м'ячем");
        var basketball = new SportType("Баскетбол", "Командна гра з кільцем і м'ячем");
        var yoga = new SportType("Йога", "Практики для гнучкості, дихання та балансу");
        var fitness = new SportType("Фітнес", "Силові та функціональні тренування");
        var swimming = new SportType("Плавання", "Заняття в басейні для всіх рівнів");
        var tennis = new SportType("Теніс", "Гра на корті з ракеткою");
        context.SportTypes.AddRange(football, basketball, yoga, fitness, swimming, tennis);

        var sykhiv = new SportCenter("SportLife Сихів", "Львів", "просп. Червоної Калини, 35", "+380 32 200 10 01", "Сучасний центр з футбольною ареною, басейном і залом йоги");
        var center = new SportCenter("SportLife Центр", "Львів", "вул. Городоцька, 120", "+380 32 200 10 02", "Тренажерний зал, баскетбольний зал і тенісний корт");
        context.SportCenters.AddRange(sykhiv, center);

        var arena = new Hall(sykhiv.Id, football.Id, "Футбольна арена", HallType.Court, 22, 1200m, "Поле зі штучним покриттям 40×20 м");
        var pool = new Hall(sykhiv.Id, swimming.Id, "Басейн 25 м", HallType.Pool, 30, 900m, "Шість доріжок, температура води 28 °C");
        var yogaStudio = new Hall(sykhiv.Id, yoga.Id, "Зал йоги", HallType.Studio, 15, 600m, "Світлий зал з килимками та реквізитом");
        var gym = new Hall(center.Id, fitness.Id, "Тренажерний зал", HallType.Gym, 40, 500m, "Кардіо- та силова зона");
        var basketballHall = new Hall(center.Id, basketball.Id, "Баскетбольний зал", HallType.Court, 20, 1000m, "Паркет, два кільця, трибуна");
        var tennisCourt = new Hall(center.Id, tennis.Id, "Тенісний корт", HallType.Court, 4, 700m, "Критий корт з хардовим покриттям");
        context.Halls.AddRange(arena, pool, yogaStudio, gym, basketballHall, tennisCourt);

        var olena = new Trainer(yoga.Id, "Олена Коваль", 8, "Сертифікований інструктор хатха- та він'яса-йоги");
        var andrii = new Trainer(football.Id, "Андрій Мельник", 12, "Колишній гравець першої ліги, тренер дитячих команд");
        var iryna = new Trainer(swimming.Id, "Ірина Шевчук", 6, "Майстер спорту з плавання");
        var taras = new Trainer(fitness.Id, "Тарас Бойко", 10, "Персональний тренер, функціональний тренінг");
        var mariia = new Trainer(tennis.Id, "Марія Гнатюк", 5, "Тренер з тенісу для дорослих і підлітків");
        var oleh = new Trainer(basketball.Id, "Олег Савчук", 9, "Тренер юнацьких баскетбольних команд");
        context.Trainers.AddRange(olena, andrii, iryna, taras, mariia, oleh);

        var sections = new List<(Section Section, DayOfWeek[] Days, TimeOnly Start, int Minutes)>
        {
            (new Section(football.Id, arena.Id, andrii.Id, "Футбол для дітей", SkillLevel.Beginner, AgeCategory.Kids, 16, 250m, "Основи техніки та командної гри"),
                [DayOfWeek.Tuesday, DayOfWeek.Thursday], new TimeOnly(17, 0), 90),
            (new Section(football.Id, arena.Id, andrii.Id, "Аматорський футбол", SkillLevel.Intermediate, AgeCategory.Adults, 20, 300m, "Ігрові тренування для дорослих"),
                [DayOfWeek.Saturday], new TimeOnly(10, 0), 120),
            (new Section(yoga.Id, yogaStudio.Id, olena.Id, "Хатха-йога", SkillLevel.Beginner, AgeCategory.Adults, 12, 220m, "Спокійна практика для початківців"),
                [DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday], new TimeOnly(9, 0), 60),
            (new Section(yoga.Id, yogaStudio.Id, olena.Id, "Йога для старшого віку", SkillLevel.Beginner, AgeCategory.Seniors, 10, 180m, "М'які вправи для суглобів і дихання"),
                [DayOfWeek.Tuesday, DayOfWeek.Thursday], new TimeOnly(11, 0), 60),
            (new Section(swimming.Id, pool.Id, iryna.Id, "Плавання для початківців", SkillLevel.Beginner, AgeCategory.Kids, 12, 260m, "Навчання плаванню з нуля"),
                [DayOfWeek.Monday, DayOfWeek.Wednesday], new TimeOnly(16, 0), 60),
            (new Section(swimming.Id, pool.Id, iryna.Id, "Спортивне плавання", SkillLevel.Advanced, AgeCategory.Teens, 15, 320m, "Підготовка до змагань"),
                [DayOfWeek.Tuesday, DayOfWeek.Thursday, DayOfWeek.Saturday], new TimeOnly(18, 0), 90),
            (new Section(fitness.Id, gym.Id, taras.Id, "Функціональний тренінг", SkillLevel.Intermediate, AgeCategory.Adults, 20, 200m, "Сила, витривалість і координація"),
                [DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday], new TimeOnly(19, 0), 60),
            (new Section(basketball.Id, basketballHall.Id, oleh.Id, "Баскетбол для підлітків", SkillLevel.Intermediate, AgeCategory.Teens, 14, 240m, "Техніка, тактика та ігрова практика"),
                [DayOfWeek.Tuesday, DayOfWeek.Friday], new TimeOnly(16, 0), 90),
            (new Section(tennis.Id, tennisCourt.Id, mariia.Id, "Теніс з тренером", SkillLevel.Beginner, AgeCategory.Adults, 4, 450m, "Заняття в малих групах"),
                [DayOfWeek.Saturday, DayOfWeek.Sunday], new TimeOnly(12, 0), 60)
        };
        context.Sections.AddRange(sections.Select(s => s.Section));

        var timeZone = ResolveTimeZone();
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utcNow, timeZone));
        var slots = new List<TimeSlot>();

        for (var offset = 1; offset <= ScheduleDays; offset++)
        {
            var day = today.AddDays(offset);

            foreach (var (section, days, start, minutes) in sections)
            {
                if (days.Contains(day.DayOfWeek))
                {
                    var startsAt = ToUtc(day, start, timeZone);
                    slots.Add(TimeSlot.ForSection(section, startsAt, startsAt.AddMinutes(minutes)));
                }
            }

            foreach (var hall in new[] { arena, pool, basketballHall, tennisCourt })
            {
                foreach (var hour in new[] { 20, 21 })
                {
                    var startsAt = ToUtc(day, new TimeOnly(hour, 0), timeZone);
                    slots.Add(TimeSlot.ForHall(hall, startsAt, startsAt.AddHours(1)));
                }
            }
        }

        context.TimeSlots.AddRange(slots);

        context.Promotions.AddRange(
            new Promotion("Зимовий старт", "Знижка 15% на всі заняття для нових і постійних клієнтів", 15, utcNow.AddDays(-1), utcNow.AddDays(30)),
            new Promotion("Тиждень плавання", "Знижка 20% на заняття та оренду басейну", 20, utcNow, utcNow.AddDays(7), swimming.Id));

        await context.SaveChangesAsync(cancellationToken);
    }

    private static DateTime ToUtc(DateOnly day, TimeOnly time, TimeZoneInfo timeZone)
    {
        var local = DateTime.SpecifyKind(day.ToDateTime(time), DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(local, timeZone);
    }

    private static TimeZoneInfo ResolveTimeZone()
    {
        foreach (var id in new[] { "Europe/Kyiv", "Europe/Kiev", "FLE Standard Time" })
        {
            if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out var timeZone))
            {
                return timeZone;
            }
        }

        return TimeZoneInfo.Utc;
    }
}
