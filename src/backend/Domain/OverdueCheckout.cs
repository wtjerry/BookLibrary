namespace BookLibrary.Domain;

public sealed record OverdueCheckoutId(Guid Id);

public sealed record OverdueCheckout(OverdueCheckoutId Id, CheckoutId CheckoutId, DateTimeOffset OverdueSince);
