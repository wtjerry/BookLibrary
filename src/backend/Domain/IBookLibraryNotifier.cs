namespace BookLibrary.Domain;

public interface IBookLibraryNotifier
{
    Task SendCheckoutsChangedAsync();

    Task SendOverduesChangedAsync();
}
