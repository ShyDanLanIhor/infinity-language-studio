using Shyryi.Extras.Interval.Enums;

namespace Shyryi.Extras.Interval.Impl;

public class TimeOnlyInterval :
    IntervalBase<TimeOnly>
{
    public TimeOnlyInterval(TimeOnly start, TimeOnly end) :
        base(start, end)
    {
    }

    public TimeOnlyInterval(TimeOnly timeOnly, TimeSpan offset) :
        base(
            offset >= TimeSpan.Zero ? timeOnly : timeOnly.Add(offset),
            offset >= TimeSpan.Zero ? timeOnly.Add(offset) : timeOnly
        )
    {
    }

    protected override TimeOnly SetInternalStart(TimeOnly value)
    {
        return value;
    }

    protected override TimeOnly SetInternalEnd(TimeOnly value)
    {
        return value;
    }

    protected override TimeOnly GetInternalStart(TimeOnly value, BoundaryType boundary = BoundaryType.Unspecified)
    {
        if (boundary is BoundaryType.Unspecified) boundary = BoundaryType.Inclusive;

        if (boundary is BoundaryType.Exclusive)
        {
            return value.AddMinutes(1);
        }

        return value;
    }

    protected override TimeOnly GetInternalEnd(TimeOnly value, BoundaryType boundary = BoundaryType.Unspecified)
    {
        if (boundary is BoundaryType.Unspecified) boundary = BoundaryType.Exclusive;

        var newValue = value;

        if (boundary is BoundaryType.Inclusive)
        {
            newValue = value.AddMinutes(-1);
        }

        return value;
    }
}
