namespace BookLibrary.Domain;

public sealed class CheckoutDataAggregator
{
    private readonly ICheckoutRepository checkoutRepository;
    private readonly IBookRepository bookRepository;
    private readonly IOverdueCheckoutRepository overdueCheckoutRepository;

    public CheckoutDataAggregator(
        ICheckoutRepository checkoutRepository,
        IBookRepository bookRepository,
        IOverdueCheckoutRepository overdueCheckoutRepository)
    {
        this.checkoutRepository = checkoutRepository;
        this.bookRepository = bookRepository;
        this.overdueCheckoutRepository = overdueCheckoutRepository;
    }

    public async Task<IReadOnlyCollection<CheckoutWithBook>> GetCheckoutsAsync()
    {
        var checkouts = await this.checkoutRepository.GetAllAsync();
        var books = await this.bookRepository.GetAllAsync();
        var overdueEntries = await this.overdueCheckoutRepository.GetAllAsync();
        var bookLookup = books.ToDictionary(b => b.Id);
        var overdueLookup = overdueEntries.ToDictionary(o => o.CheckoutId);

        return
        [
            .. checkouts.Select(
                checkout => new CheckoutWithBook(
                    checkout.Id,
                    checkout.BookId,
                    bookLookup[checkout.BookId].Title,
                    checkout.CheckoutDate,
                    checkout.ReturnBy,
                    overdueLookup.ContainsKey(checkout.Id),
                    overdueLookup.TryGetValue(checkout.Id, out var overdue) ? overdue.OverdueSince : null))
        ];
    }
}

public sealed record CheckoutWithBook(
    CheckoutId Id,
    BookId BookId,
    string BookTitle,
    DateTimeOffset CheckoutDate,
    DateTimeOffset ReturnBy,
    bool IsOverdue,
    DateTimeOffset? OverdueSince);
