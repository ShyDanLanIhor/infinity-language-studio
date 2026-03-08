namespace Shyryi.Extras.Interval.Interfaces;

public interface IInterval<TStartEnd>
    where TStartEnd : IComparable<TStartEnd>
{
    public TStartEnd Start { get; set; }

    public TStartEnd GetInclusiveStart();

    public TStartEnd GetExclusiveStart();

    public TStartEnd End { get; set; }

    public TStartEnd GetInclusiveEnd();

    public TStartEnd GetExclusiveEnd();
}
