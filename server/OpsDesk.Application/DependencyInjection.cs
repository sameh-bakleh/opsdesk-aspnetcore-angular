using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace OpsDesk.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);
        services.AddScoped<Services.IAuthService, Services.AuthService>();
        services.AddScoped<Services.IClientService, Services.ClientService>();
        services.AddScoped<Services.ITicketService, Services.TicketService>();
        services.AddScoped<Services.IUserService, Services.UserService>();
        services.AddScoped<Services.IDashboardService, Services.DashboardService>();
        return services;
    }
}
