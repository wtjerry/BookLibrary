namespace BookLibrary.Infrastructure;

using System.Collections.Concurrent;
using BookLibrary.Domain;

public sealed class InMemoryCheckoutRepository : ICheckoutRepository
{
    private readonly ConcurrentDictionary<CheckoutId, Checkout> checkouts = new();

    public Task<IReadOnlyCollection<Checkout>> GetAllAsync() =>
        Task.FromResult<IReadOnlyCollection<Checkout>>([.. this.checkouts.Values]);

    public Task AddAsync(Checkout checkout)
    {
        this.checkouts.TryAdd(checkout.Id, checkout);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(CheckoutId id)
    {
        this.checkouts.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}
