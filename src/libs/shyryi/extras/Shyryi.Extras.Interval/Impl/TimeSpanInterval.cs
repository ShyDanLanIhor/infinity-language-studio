using Shyryi.Extras.Interval.Enums;

namespace Shyryi.Extras.Interval.Impl;

public class TimeSpanInterval :
    IntervalBase<TimeSpan>
{
    public TimeSpanInterval(TimeSpan start, TimeSpan end) :
        base(start, end)
    {
    }

    public TimeSpanInterval(TimeOnly start, TimeOnly end) :
        base(start.ToTimeSpan(), end.ToTimeSpan())
    {
    }

    protected override TimeSpan SetInternalStart(TimeSpan value)
    {
        return value;
    }

    protected override TimeSpan SetInternalEnd(TimeSpan value)
    {
        return value;
    }

    protected override TimeSpan GetInternalStart(TimeSpan value, BoundaryType boundary = BoundaryType.Unspecified)
    {
        if (boundary is BoundaryType.Unspecified) boundary = BoundaryType.Inclusive;

        if (boundary is BoundaryType.Exclusive)
        {
            return value.Add(TimeSpan.FromTicks(1));
        }

        return value;
    }

    protected override TimeSpan GetInternalEnd(TimeSpan value, BoundaryType boundary = BoundaryType.Unspecified)
    {
        if (boundary is BoundaryType.Unspecified) boundary = BoundaryType.Exclusive;

        var newValue = value;

        if (boundary is BoundaryType.Inclusive)
        {
            newValue = value.Add(-TimeSpan.FromTicks(1));
        }

        return value;
    }
}
