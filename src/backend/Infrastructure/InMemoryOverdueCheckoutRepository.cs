namespace BookLibrary.Infrastructure;

using System.Collections.Concurrent;
using BookLibrary.Domain;

public sealed class InMemoryOverdueCheckoutRepository : IOverdueCheckoutRepository
{
    private readonly ConcurrentDictionary<OverdueCheckoutId, OverdueCheckout> overdueCheckouts = new();

    public Task<IReadOnlyCollection<OverdueCheckout>> GetAllAsync() =>
        Task.FromResult<IReadOnlyCollection<OverdueCheckout>>([.. this.overdueCheckouts.Values]);

    public Task AddAsync(OverdueCheckout overdueCheckout)
    {
        this.overdueCheckouts.TryAdd(overdueCheckout.Id, overdueCheckout);
        return Task.CompletedTask;
    }
}
