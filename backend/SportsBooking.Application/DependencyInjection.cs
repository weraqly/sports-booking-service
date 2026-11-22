using Microsoft.Extensions.DependencyInjection;
using SportsBooking.Application.Auth;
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
        return services;
    }
}
