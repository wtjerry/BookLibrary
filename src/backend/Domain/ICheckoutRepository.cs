namespace BookLibrary.Domain;

public interface ICheckoutRepository
{
    Task<IReadOnlyCollection<Checkout>> GetAllAsync();

    Task AddAsync(Checkout checkout);

    Task RemoveAsync(CheckoutId id);
}
