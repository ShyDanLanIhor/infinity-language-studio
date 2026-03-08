using Shyryi.Extras.Interval.Enums;

namespace Shyryi.Extras.Interval.Impl;

public class DateTimeInterval :
    IntervalBase<DateTime>
{
    public DateTimeInterval(DateTime start, DateTime end) :
        base(start, end)
    {
    }

    public DateTimeInterval(DateTime dateTime, TimeSpan offset) :
        base(
            offset >= TimeSpan.Zero ? dateTime : dateTime.Add(offset),
            offset >= TimeSpan.Zero ? dateTime.Add(offset) : dateTime
        )
    {
    }

    public DateTimeInterval(DateTime start, TimeOnly endTime) :
        base(start, start.Add(endTime.ToTimeSpan()))
    {
    }

    public DateTimeInterval(TimeOnly startTime, DateTime end) :
        base(end.Add(-startTime.ToTimeSpan()), end)
    {
    }

    protected override DateTime GetInternalStart(DateTime value, BoundaryType boundary = BoundaryType.Unspecified)
    {
        if (boundary is BoundaryType.Unspecified) boundary = BoundaryType.Inclusive;

        if (boundary is BoundaryType.Exclusive)
        {
            return value.AddTicks(1);
        }

        return value;
    }

    protected override DateTime GetInternalEnd(DateTime value, BoundaryType boundary = BoundaryType.Unspecified)
    {
        if (boundary is BoundaryType.Unspecified) boundary = BoundaryType.Exclusive;

        if (boundary is BoundaryType.Exclusive)
        {
            return value.AddTicks(-1);
        }

        return value;
    }
}
