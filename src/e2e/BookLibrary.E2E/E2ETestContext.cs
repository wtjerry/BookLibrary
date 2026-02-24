namespace BookLibrary.E2E;

using Microsoft.Extensions.Configuration;
using NUnit.Framework;

[SetUpFixture]
public sealed class E2ETestContext
{
    public static string FrontendUrl { get; private set; } = string.Empty;

    [OneTimeSetUp]
    public void GlobalSetup()
    {
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
#if DEBUG
            .AddJsonFile("appsettings.Development.json", optional: true)
#endif
            .Build();

        FrontendUrl = config["FrontendUrl"]
            ?? throw new InvalidOperationException("FrontendUrl not set in configuration");
    }
}
