using Microsoft.Extensions.DependencyInjection;
using SportsBooking.Application.Auth;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Bookings.Pricing;
using SportsBooking.Application.Bookings.Validation;
using SportsBooking.Application.Catalog.Admin;
using SportsBooking.Application.Users;

namespace SportsBooking.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProfileService, ProfileService>();
        services.AddScoped<IUserAdminService, UserAdminService>();
        services.AddScoped<ISportTypeAdminService, SportTypeAdminService>();
        services.AddScoped<ISportCenterAdminService, SportCenterAdminService>();
        services.AddScoped<IHallAdminService, HallAdminService>();
        services.AddScoped<ITrainerAdminService, TrainerAdminService>();
        services.AddScoped<ISectionAdminService, SectionAdminService>();
        services.AddScoped<ITimeSlotAdminService, TimeSlotAdminService>();

        services.AddScoped<SlotAvailabilityHandler>();
        services.AddScoped<DuplicateBookingHandler>();
        services.AddScoped<AgeRestrictionHandler>();
        services.AddScoped<DailyLimitHandler>();
        services.AddScoped<IBookingValidationChain, BookingValidationChain>();
        services.AddScoped<IBookingPriceCalculator, SlotPriceCalculator>();
        services.AddScoped<IBookingFacade, BookingFacade>();
        services.AddScoped<IBookingLifecycleService, BookingLifecycleService>();
        return services;
    }
}
