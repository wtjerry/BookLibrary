namespace BookLibrary.Hosting;

using BookLibrary.Api.UI;
using BookLibrary.Domain;
using BookLibrary.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

internal sealed class Startup
{
    public Startup(IConfiguration configuration)
    {
        this.Configuration = configuration;
    }

    private IConfiguration Configuration { get; }

    public void Configure(
        IApplicationBuilder app,
        IWebHostEnvironment environment)
    {
        var corsAllowList = this.Configuration
            .GetRequiredSection("CorsAllowList")
            .Get<List<string>>()!
            .ToArray();

        app.UseCors(
            x =>
                x
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials()
                    .WithOrigins(corsAllowList));

        app.UseRouting()
            .UseEndpoints(endpoint =>
            {
                endpoint.MapControllers();
                endpoint.MapHub<BookLibraryHub>(
                    "/notifications/book-library",
                    o => o.AllowStatefulReconnects = true);
            });

        if (environment.IsDevelopment())
        {
            app.UseSwagger()
                .UseSwaggerUI();
        }
    }

    public static void ConfigureServices(IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddControllers();
        services.AddSignalR();
        services.AddTransient<IBookLibraryNotifier, BookLibraryNotifier>();
        services.AddBookLibrary();
    }
}
