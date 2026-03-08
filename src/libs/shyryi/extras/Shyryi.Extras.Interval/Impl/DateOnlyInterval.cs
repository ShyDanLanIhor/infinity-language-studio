using Shyryi.Essentials.Utils.Primitive;
using Shyryi.Extras.Interval.Enums;

namespace Shyryi.Extras.Interval.Impl;

public class DateOnlyInterval :
    IntervalBase<DateOnly>
{
    public DateOnlyInterval(DateOnly start, DateOnly end) :
        base(start, end)
    {
    }

    public DateOnlyInterval(DateOnly date, int offset) :
        base(
            offset >= 0 ? date : date.AddDays(offset),
            offset >= 0 ? date.AddDays(offset) : date
        )
    {
    }

    public DateOnlyInterval(DateTime start, DateTime end) :
        base(start.ToDateOnly(), end.ToDateOnly())
    {
    }

    protected override DateOnly SetInternalStart(DateOnly value)
    {
        return value;
    }

    protected override DateOnly SetInternalEnd(DateOnly value)
    {
        return value;
    }

    protected override DateOnly GetInternalStart(DateOnly value, BoundaryType boundary = BoundaryType.Unspecified)
    {
        if (boundary is BoundaryType.Unspecified) boundary = BoundaryType.Inclusive;

        if (boundary is BoundaryType.Exclusive)
        {
            return value.AddDays(1);
        }

        return value;
    }

    protected override DateOnly GetInternalEnd(DateOnly value, BoundaryType boundary = BoundaryType.Unspecified)
    {
        if (boundary is BoundaryType.Unspecified) boundary = BoundaryType.Exclusive;

        var newValue = value;

        if (boundary is BoundaryType.Inclusive)
        {
            newValue = value.AddDays(-1);
        }

        return value;
    }
}
