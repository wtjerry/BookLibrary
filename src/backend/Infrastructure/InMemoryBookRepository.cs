namespace BookLibrary.Infrastructure;

using System.Collections.Concurrent;
using BookLibrary.Domain;

public sealed class InMemoryBookRepository : IBookRepository
{
    private readonly ConcurrentDictionary<BookId, Book> books = new(
        new[]
        {
            CreateBook("The Great Gatsby"),
            CreateBook("1984"),
            CreateBook("To Kill a Mockingbird"),
            CreateBook("Pride and Prejudice"),
            CreateBook("The Catcher in the Rye"),
        }.ToDictionary(book => book.Id));

    public Task<IReadOnlyCollection<Book>> GetAllAsync() =>
        Task.FromResult<IReadOnlyCollection<Book>>([.. this.books.Values]);

    private static Book CreateBook(string title) =>
        new(new BookId(Guid.NewGuid()), title);
}
