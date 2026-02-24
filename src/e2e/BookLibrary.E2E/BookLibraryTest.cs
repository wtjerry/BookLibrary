namespace BookLibrary.E2E;

using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;

[TestFixture]
public abstract class BookLibraryTest : BrowserTest
{
    protected IBrowserContext Context { get; set; } = null!;

    protected IPage Page { get; private set; } = null!;

    [SetUp]
    public async Task SetupAsync()
    {
        this.Context = await this.NewContext(new BrowserNewContextOptions
        {
            BaseURL = E2ETestContext.FrontendUrl,
            IgnoreHTTPSErrors = true,
            ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
        });

        this.Page = await this.Context.NewPageAsync();
    }
}
