namespace BookLibrary.Api.UI;

using BookLibrary.Domain;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/ui/[controller]")]
public sealed class BooksController : ControllerBase
{
    private readonly CatalogDataAggregator catalogDataAggregator;

    public BooksController(CatalogDataAggregator catalogDataAggregator)
    {
        this.catalogDataAggregator = catalogDataAggregator;
    }

    [HttpGet]
    public async Task<IActionResult> GetBooksAsync()
    {
        var books = await this.catalogDataAggregator.GetBooksAsync();
        return this.Ok(books.Select(book => new BookModel(book.Id.Id, book.Title)).ToList());
    }
}

file sealed record BookModel(Guid Id, string Title);
