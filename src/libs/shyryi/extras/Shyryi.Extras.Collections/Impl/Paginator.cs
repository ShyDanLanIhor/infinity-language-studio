using Shyryi.Extras.Collections.Interfaces;
using System.Collections;

namespace Shyryi.Extras.Collections.Impl;

public class Paginator<TItem> :
    IPaginator<TItem>
{
    public int PageSize => Definition.PageSize;

    public int PageIndex { get; protected set; }

    public IPagedArray<TItem> Page { get; protected set; } = null!;

    public bool CanNavigateNext => CanNavigateTo(PageIndex + 1);

    public bool CanNavigatePrevious => CanNavigateTo(PageIndex - 1);

    protected DefinitionBase Definition { get; set; } = null!;

    public static async Task<Paginator<TItem>> CreateAsync(EnumerableDefinition enumerableDef)
    {
        var paginator = new Paginator<TItem>(enumerableDef);

        await paginator.NavigateToAsync(1);

        return paginator;
    }

    internal Paginator(EnumerableDefinition enumerableDef)
    {
        Definition = enumerableDef;
    }

    public Task NavigateNextAsync() => NavigateToAsync(PageIndex + 1);

    public Task NavigatePreviousAsync() => NavigateToAsync(PageIndex - 1);

    public virtual bool CanNavigateTo(int index) => PageIndex > 0 && PageIndex < PageCount;

    public virtual Task NavigateToAsync(int index)
    {
        if (CanNavigateTo(index)) throw new InvalidOperationException();

        PageIndex = index;

        switch (Definition)
        {
            case EnumerableDefinition enumerableDef:
                var items = enumerableDef.Items.Skip(PageSize * PageIndex).Take(PageSize);

                Page = new PagedArray(items)
                {
                    PageIndex = PageIndex,
                };
                break;
            default:
                break;
        }

        return Task.CompletedTask;
    }

    public int PageCount => Definition switch
    {
        DefinitionBase def => def.Count / Definition.PageSize,
        _ => 0,
    };

    public class PagedArray :
        IPagedArray<TItem>
    {
        private TItem[] _items { get; }

        public required int PageIndex { get; init; }

        public PagedArray(IEnumerable<TItem> items)
        {
            _items = items.ToArray();
        }

        public IEnumerator<TItem> GetEnumerator() => ((IEnumerable<TItem>)_items).GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public class EnumerableDefinition :
        DefinitionBase
    {
        public override int Count => Items.Count();

        public IEnumerable<TItem> Items { get; init; } = Array.Empty<TItem>();
    }

    public abstract class DefinitionBase
    {
        public const int DefaultPageSize = 10;

        public abstract int Count { get; }

        public int PageSize { get; init; } = DefaultPageSize;
    }
}
