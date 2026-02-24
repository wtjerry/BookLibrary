namespace BookLibrary.Api.UI;

using BookLibrary.Domain;
using Microsoft.AspNetCore.SignalR;

public sealed class BookLibraryNotifier : IBookLibraryNotifier
{
    private readonly IHubContext<BookLibraryHub> hubContext;

    public BookLibraryNotifier(IHubContext<BookLibraryHub> hubContext)
    {
        this.hubContext = hubContext;
    }

    public async Task SendCheckoutsChangedAsync() =>
        await this.hubContext.Clients.All.SendAsync("CheckoutsChanged");

    public async Task SendOverduesChangedAsync() =>
        await this.hubContext.Clients.All.SendAsync("OverduesChanged");
}
