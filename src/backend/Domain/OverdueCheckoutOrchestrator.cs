namespace BookLibrary.Domain;

public sealed class OverdueCheckoutOrchestrator
{
    private readonly ICheckoutRepository checkoutRepository;
    private readonly IOverdueCheckoutRepository overdueCheckoutRepository;
    private readonly IBookLibraryNotifier notifier;

    public OverdueCheckoutOrchestrator(
        ICheckoutRepository checkoutRepository,
        IOverdueCheckoutRepository overdueCheckoutRepository,
        IBookLibraryNotifier notifier)
    {
        this.checkoutRepository = checkoutRepository;
        this.overdueCheckoutRepository = overdueCheckoutRepository;
        this.notifier = notifier;
    }

    public async Task EvaluateOverdueCheckoutsAsync()
    {
        var checkouts = await this.checkoutRepository.GetAllAsync();
        var overdueEntries = await this.overdueCheckoutRepository.GetAllAsync();
        var overdueCheckoutIds = new HashSet<CheckoutId>(overdueEntries.Select(o => o.CheckoutId));

        foreach (var checkout in checkouts)
        {
            if (checkout.ReturnBy < DateTimeOffset.UtcNow && !overdueCheckoutIds.Contains(checkout.Id))
            {
                var overdueCheckout = new OverdueCheckout(
                    new OverdueCheckoutId(Guid.NewGuid()),
                    checkout.Id,
                    checkout.ReturnBy);

                await this.overdueCheckoutRepository.AddAsync(overdueCheckout);
            }
        }

        await this.notifier.SendOverduesChangedAsync();
    }
}
