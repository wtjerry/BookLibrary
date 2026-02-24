namespace BookLibrary.E2E;

using NUnit.Framework;

public class BookCatalogTests : BookLibraryTest
{
    [Test]
    public async Task ShouldDisplayAtLeastOneBookEntryAsync()
    {
        await this.Page.GotoAsync("/");

        var bookRows = this.Page.Locator("table").First.Locator("tbody tr");

        await this.Expect(bookRows.First).ToBeVisibleAsync();
        await this.Expect(bookRows).Not.ToHaveCountAsync(0);
    }
}
