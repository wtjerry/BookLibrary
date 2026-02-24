namespace BookLibrary.Domain;

public sealed class CheckoutOrchestrator
{
    private static readonly TimeSpan CheckoutPeriod = TimeSpan.FromSeconds(20);

    private readonly ICheckoutRepository checkoutRepository;
    private readonly IBookLibraryNotifier notifier;

    public CheckoutOrchestrator(
        ICheckoutRepository checkoutRepository,
        IBookLibraryNotifier notifier)
    {
        this.checkoutRepository = checkoutRepository;
        this.notifier = notifier;
    }

    public async Task CheckoutBookAsync(BookId bookId)
    {
        var now = DateTimeOffset.UtcNow;
        var checkout = new Checkout(
            new CheckoutId(Guid.NewGuid()),
            bookId,
            now,
            now + CheckoutPeriod);

        await this.checkoutRepository.AddAsync(checkout);
        await this.notifier.SendCheckoutsChangedAsync();
    }

    public async Task ReturnBookAsync(CheckoutId checkoutId)
    {
        await this.checkoutRepository.RemoveAsync(checkoutId);
        await this.notifier.SendCheckoutsChangedAsync();
    }
}
