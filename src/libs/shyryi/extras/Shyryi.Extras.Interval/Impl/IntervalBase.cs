using Shyryi.Extras.Interval.Enums;
using Shyryi.Extras.Interval.Interfaces;

namespace Shyryi.Extras.Interval.Impl;

public abstract class IntervalBase<TStartEnd> :
    IInterval<TStartEnd>
    where TStartEnd : IComparable<TStartEnd>
{
    public IntervalBase(TStartEnd start, TStartEnd end)
    {
        _start = SetInternalStart(start);
        _end = SetInternalEnd(end);
    }

    private TStartEnd _start;

    public TStartEnd Start
    {
        get => GetInternalStart(_start);
        set
        {
            if (EqualityComparer<TStartEnd>.Default.Equals(_start, value)) return;

            _start = SetInternalStart(value);
        }
    }

    public TStartEnd GetInclusiveStart() => GetInternalStart(_start, BoundaryType.Inclusive);

    public TStartEnd GetExclusiveStart() => GetInternalStart(_start, BoundaryType.Exclusive);

    protected virtual TStartEnd GetInternalStart(TStartEnd value, BoundaryType boundary = BoundaryType.Unspecified) => value;

    protected virtual TStartEnd SetInternalStart(TStartEnd value) => value;

    private TStartEnd _end;

    public TStartEnd End
    {
        get => GetInternalStart(_end);
        set
        {
            if (EqualityComparer<TStartEnd>.Default.Equals(_start, value)) return;

            _end = SetInternalEnd(value);
        }
    }

    public TStartEnd GetInclusiveEnd() => GetInternalEnd(_end, BoundaryType.Inclusive);

    public TStartEnd GetExclusiveEnd() => GetInternalEnd(_end, BoundaryType.Exclusive);

    protected virtual TStartEnd GetInternalEnd(TStartEnd value, BoundaryType boundary = BoundaryType.Unspecified) => value;

    protected virtual TStartEnd SetInternalEnd(TStartEnd value) => value;

    public readonly struct ContainsState(IntervalBase<TStartEnd> interval)
    {
        internal readonly IntervalBase<TStartEnd> Interval => interval;

        public readonly struct InclusiveState(IntervalBase<TStartEnd> interval)
        {
            internal readonly IntervalBase<TStartEnd> Interval => interval;
        }

        public readonly struct ExclusiveState(IntervalBase<TStartEnd> interval)
        {
            internal readonly IntervalBase<TStartEnd> Interval => interval;
        }
    }

    public readonly struct ExcludesState(IntervalBase<TStartEnd> interval)
    {
        internal readonly IntervalBase<TStartEnd> Interval => interval;

        public readonly struct InclusiveState(IntervalBase<TStartEnd> interval)
        {
            internal readonly IntervalBase<TStartEnd> Interval => interval;
        }

        public readonly struct ExclusiveState(IntervalBase<TStartEnd> interval)
        {
            internal readonly IntervalBase<TStartEnd> Interval => interval;
        }
    }
}
