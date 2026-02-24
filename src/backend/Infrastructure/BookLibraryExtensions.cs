namespace BookLibrary.Infrastructure;

using BookLibrary.Domain;
using Microsoft.Extensions.DependencyInjection;

public static class BookLibraryExtensions
{
    public static IServiceCollection AddBookLibrary(this IServiceCollection services)
    {
        services.AddSingleton<IBookRepository, InMemoryBookRepository>();
        services.AddTransient<CatalogDataAggregator>();
        services.AddSingleton<ICheckoutRepository, InMemoryCheckoutRepository>();
        services.AddSingleton<IOverdueCheckoutRepository, InMemoryOverdueCheckoutRepository>();
        services.AddTransient<CheckoutDataAggregator>();
        services.AddTransient<CheckoutOrchestrator>();
        services.AddTransient<OverdueCheckoutOrchestrator>();

        return services;
    }
}
