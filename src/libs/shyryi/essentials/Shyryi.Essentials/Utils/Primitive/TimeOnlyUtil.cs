namespace Shyryi.Essentials.Utils.Primitive;

public static class TimeOnlyUtil
{
    public static TimeOnly ToTimeOnly(this TimeSpan timeSpan) => TimeOnly.FromTimeSpan(timeSpan);
}
