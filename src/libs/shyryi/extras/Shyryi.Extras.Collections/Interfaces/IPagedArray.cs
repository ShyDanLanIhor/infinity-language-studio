namespace Shyryi.Extras.Collections.Interfaces;

public interface IPagedArray<TItem> :
    IEnumerable<TItem>
{
    public int PageIndex { get; }
}
