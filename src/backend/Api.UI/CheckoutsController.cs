namespace BookLibrary.Api.UI;

using BookLibrary.Domain;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/ui/[controller]")]
public sealed class CheckoutsController : ControllerBase
{
    private readonly CheckoutDataAggregator checkoutDataAggregator;
    private readonly CheckoutOrchestrator checkoutOrchestrator;
    private readonly OverdueCheckoutOrchestrator overdueCheckoutOrchestrator;

    public CheckoutsController(
        CheckoutDataAggregator checkoutDataAggregator,
        CheckoutOrchestrator checkoutOrchestrator,
        OverdueCheckoutOrchestrator overdueCheckoutOrchestrator)
    {
        this.checkoutDataAggregator = checkoutDataAggregator;
        this.checkoutOrchestrator = checkoutOrchestrator;
        this.overdueCheckoutOrchestrator = overdueCheckoutOrchestrator;
    }

    [HttpGet]
    public async Task<IActionResult> GetCheckoutsAsync()
    {
        var checkouts = await this.checkoutDataAggregator.GetCheckoutsAsync();
        var result = checkouts.Select(
            c => new CheckoutModel(c.Id.Id, c.BookId.Id, c.BookTitle, c.CheckoutDate, c.ReturnBy, c.IsOverdue, c.OverdueSince));
        return this.Ok(result);
    }

    [HttpPut("{bookId}")]
    public async Task<IActionResult> CheckoutBookAsync(Guid bookId)
    {
        await this.checkoutOrchestrator.CheckoutBookAsync(new BookId(bookId));

        return this.Ok();
    }

    [HttpDelete("{checkoutId}")]
    public async Task<IActionResult> ReturnBookAsync(Guid checkoutId)
    {
        await this.checkoutOrchestrator.ReturnBookAsync(new CheckoutId(checkoutId));

        return this.Ok();
    }

    [HttpPost("evaluate-overdue")]
    public async Task<IActionResult> EvaluateOverdueAsync()
    {
        await this.overdueCheckoutOrchestrator.EvaluateOverdueCheckoutsAsync();

        return this.Ok();
    }
}

file sealed record CheckoutModel(
    Guid Id,
    Guid BookId,
    string BookTitle,
    DateTimeOffset CheckoutDate,
    DateTimeOffset ReturnBy,
    bool IsOverdue,
    DateTimeOffset? OverdueSince);
