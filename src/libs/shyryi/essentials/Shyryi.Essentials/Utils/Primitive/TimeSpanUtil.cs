namespace Shyryi.Essentials.Utils.Primitive;

public static class TimeSpanUtil
{
    public static TimeSpan ToTimeSpan(this TimeOnly timeOnly)
        => new TimeSpan(timeOnly.Ticks);
}
