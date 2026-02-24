namespace BookLibrary.Domain;

public interface IOverdueCheckoutRepository
{
    Task<IReadOnlyCollection<OverdueCheckout>> GetAllAsync();

    Task AddAsync(OverdueCheckout overdueCheckout);
}
