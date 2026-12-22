using AuraWealth.MarketData.Application.Services;
using AuraWealth.MarketData.Contracts;
using AuraWealth.MarketData.Domain.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace AuraWealth.MarketData.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddMarketDataApplicationServices(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(assembly);
        });

        services.AddValidatorsFromAssembly(assembly);

        services.AddSingleton<IMarketSessionService, ExchangeClockService>();
        services.AddScoped<IMarketDataProvider, MarketDataProvider>();

        return services;
    }
}