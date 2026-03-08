namespace Shyryi.Extras.Collections.Interfaces;

public interface IPaginator<TItem>
{
    int PageCount { get; }

    int PageSize { get; }

    int PageIndex { get; }

    IPagedArray<TItem> Page { get; }

    bool CanNavigateNext { get; }

    Task NavigateNextAsync();

    bool CanNavigatePrevious { get; }

    Task NavigatePreviousAsync();

    bool CanNavigateTo(int index);

    Task NavigateToAsync(int index);
}
