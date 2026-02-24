namespace BookLibrary.Domain;

public interface IBookRepository
{
    Task<IReadOnlyCollection<Book>> GetAllAsync();
}
