namespace BookLibrary.Hosting;

using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

internal static class Program
{
    public static Task Main(string[] args) =>
        CreateHostBuilder(args)
            .Build()
            .RunAsync();

    internal static IHostBuilder CreateHostBuilder(string[] args) =>
        Host
            .CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(
                webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
}
