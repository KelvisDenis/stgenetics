using GoodHamburger.Application.Services;
using GoodHamburger.Domain.Interfaces;
using GoodHamburger.Domain.Repositories;
using GoodHamburger.Infra.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace GoodHamburger.Infra.Configs;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IMenuRepository, InMemoryMenuRepository>();
        services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
        services.AddScoped<IOrderPricingService, OrderPricingService>();
        services.AddScoped<MenuService>();
        services.AddScoped<OrderService>();

        return services;
    }
}
