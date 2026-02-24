namespace BookLibrary.Domain;

public sealed class CatalogDataAggregator
{
    private readonly IBookRepository bookRepository;

    public CatalogDataAggregator(IBookRepository bookRepository)
    {
        this.bookRepository = bookRepository;
    }

    public Task<IReadOnlyCollection<Book>> GetBooksAsync() =>
        this.bookRepository.GetAllAsync();
}
