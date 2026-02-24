namespace BookLibrary.Domain;

public sealed record CheckoutId(Guid Id);

public sealed record Checkout(CheckoutId Id, BookId BookId, DateTimeOffset CheckoutDate, DateTimeOffset ReturnBy);
