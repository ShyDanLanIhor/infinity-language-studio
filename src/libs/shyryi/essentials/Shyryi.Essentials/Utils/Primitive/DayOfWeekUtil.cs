namespace Shyryi.Essentials.Utils.Primitive;

public static class DayOfWeekUtil
{
    public static class Constant
    {
        public const byte DayOfWeekCount = 7;

        public const DayOfWeek StartDayOfWeek = DayOfWeek.Monday;
        public const DayOfWeek EndDayOfWeek = DayOfWeek.Sunday;

        public static readonly DayOfWeek[] DefaultWeekends = new[]
        {
            DayOfWeek.Saturday,
            DayOfWeek.Sunday,
        };

        public static readonly DayOfWeek[] DefaultWorkDays = new[]
        {
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday,
        };
    }

    public static byte CountDaysUntilNext(this DayOfWeek current, DayOfWeek target)
    {
        byte cur = current.GetIndex();
        byte dest = target.GetIndex();

        byte offset = cur < dest
                    ? (byte)(dest - cur)
                    : (byte)(Constant.DayOfWeekCount - cur + dest);

        return offset;
    }

    public static byte CountDaysSinceLast(this DayOfWeek thisDayOfWeek, DayOfWeek dayOfWeek)
    {
        byte curDateIndex = thisDayOfWeek.GetIndex();
        byte destDateIndex = dayOfWeek.GetIndex();

        byte offset = curDateIndex > destDateIndex
                    ? (byte)(curDateIndex - destDateIndex)
                    : (byte)(Constant.DayOfWeekCount - destDateIndex + curDateIndex);

        return offset;
    }

    public static DayOfWeek GetNextDay(this DayOfWeek dayOfWeek)
        => (DayOfWeek)((dayOfWeek.GetIndex() + 1) % Constant.DayOfWeekCount);

    public static DayOfWeek GetLastDay(this DayOfWeek dayOfWeek)
        => (DayOfWeek)((dayOfWeek.GetIndex() - 1 + Constant.DayOfWeekCount) % Constant.DayOfWeekCount);

    public static IEnumerable<DayOfWeek> GetNextDaysUntil(this DayOfWeek dayOfWeek, DayOfWeek target)
    {
        var current = dayOfWeek.GetNextDay();
        while (current != target)
        {
            yield return current;
            current = current.GetNextDay();
        }
    }

    public static IEnumerable<DayOfWeek> GetNextDaysUntilInclusive(this DayOfWeek dayOfWeek, DayOfWeek target)
        => dayOfWeek.GetNextDaysUntil(target).Append(target);

    public static IEnumerable<DayOfWeek> GetDaysUntil(this DayOfWeek dayOfWeek, DayOfWeek target)
        => dayOfWeek.GetNextDaysUntil(target).Prepend(dayOfWeek);

    public static IEnumerable<DayOfWeek> GetAllNextDays(this DayOfWeek dayOfWeek) => dayOfWeek.GetNextDaysUntilInclusive(dayOfWeek);

    public static IEnumerable<DayOfWeek> GetLastDaysSince(this DayOfWeek dayOfWeek, DayOfWeek target)
    {
        var current = dayOfWeek.GetLastDay();
        while (current != target)
        {
            yield return current;
            current = current.GetLastDay();
        }
    }

    public static IEnumerable<DayOfWeek> GetLastDaysSinceInclusive(this DayOfWeek dayOfWeek, DayOfWeek target)
        => dayOfWeek.GetLastDaysSince(target).Append(target);

    public static IEnumerable<DayOfWeek> GetDaysSince(this DayOfWeek dayOfWeek, DayOfWeek target)
        => dayOfWeek.GetLastDaysSince(target).Prepend(dayOfWeek);

    public static IEnumerable<DayOfWeek> GetAllLastDays(this DayOfWeek dayOfWeek) => dayOfWeek.GetLastDaysSinceInclusive(dayOfWeek);

    public static byte GetIndex(this DayOfWeek day) => (byte)(day + 1);

    public static bool IsWeekend(this DayOfWeek dayOfWeek, DayOfWeek[] weekends = null!)
    {
        if (weekends is null)
        {
            weekends = Constant.DefaultWeekends;
        }

        return weekends.Contains(dayOfWeek);
    }

    public static bool IsWorkDay(this DayOfWeek dayOfWeek, DayOfWeek[] workDays = null!)
    {
        if (workDays is null)
        {
            workDays = Constant.DefaultWorkDays;
        }

        return workDays.Contains(dayOfWeek);
    }
}
