using Microsoft.Extensions.DependencyInjection;
using SportsBooking.Application.Auth;
using SportsBooking.Application.Bookings;
using SportsBooking.Application.Bookings.Pricing;
using SportsBooking.Application.Bookings.Pricing.Strategies;
using SportsBooking.Application.Bookings.Validation;
using SportsBooking.Application.Memberships;
using SportsBooking.Application.Memberships.Factories;
using SportsBooking.Application.Payments;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Domain.Entities;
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
        services.AddSingleton<ILoyaltyPricingStrategy, StandardPricingStrategy>();
        services.AddSingleton<ILoyaltyPricingStrategy, PremiumPricingStrategy>();
        services.AddSingleton<ILoyaltyPricingStrategy, CorporatePricingStrategy>();
        services.AddSingleton<ILoyaltyPricingStrategyResolver, LoyaltyPricingStrategyResolver>();
        services.AddScoped(provider => BookingPriceCalculatorFactory.Create(
            provider.GetRequiredService<IMembershipRepository>(),
            provider.GetRequiredService<ILoyaltyPricingStrategyResolver>(),
            provider.GetRequiredService<IRepository<Promotion>>()));
        services.AddScoped<IBookingFacade, BookingFacade>();
        services.AddScoped<IBookingLifecycleService, BookingLifecycleService>();

        services.AddSingleton<IMembershipFactoryProvider, MembershipFactoryProvider>();
        services.AddScoped<IMembershipService, MembershipService>();
        services.AddScoped<IPaymentService, PaymentService>();
        return services;
    }
}
