namespace BookLibrary.Domain;

public sealed record BookId(Guid Id);

public sealed record Book(BookId Id, string Title);
