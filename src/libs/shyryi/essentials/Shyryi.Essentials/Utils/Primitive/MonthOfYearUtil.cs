using Shyryi.Essentials.Enums;

namespace Shyryi.Essentials.Utils.Primitive;

public static class MonthOfYearUtil
{
    public static class Constant
    {
        public const int MonthOfYearCount = 12;
    }

    public static byte GetIndex(this MonthOfYear month) => (byte)month;

    public static MonthOfYear[] GetMonths(this QuarterOfYear quarter)
        => quarter switch
        {
            QuarterOfYear.FirstQuarter => QuarterOfYearUtil.MonthsOfYearFor.FirstQuarter,
            QuarterOfYear.SecondQuarter => QuarterOfYearUtil.MonthsOfYearFor.SecondQuarter,
            QuarterOfYear.ThirdQuarter => QuarterOfYearUtil.MonthsOfYearFor.ThirdQuarter,
            QuarterOfYear.FourthQuarter => QuarterOfYearUtil.MonthsOfYearFor.FourthQuarter,

            _ => throw new ArgumentOutOfRangeException(nameof(quarter), quarter, null),
        };

    public static MonthOfYear[] GetMonths(this SeasonOfYear season)
        => season switch
        {
            SeasonOfYear.Winter => SeasonOfYearUtil.MonthsOfYearFor.Winter,
            SeasonOfYear.Spring => SeasonOfYearUtil.MonthsOfYearFor.Spring,
            SeasonOfYear.Summer => SeasonOfYearUtil.MonthsOfYearFor.Summer,
            SeasonOfYear.Autumn => SeasonOfYearUtil.MonthsOfYearFor.Autumn,

            _ => throw new ArgumentOutOfRangeException(nameof(season), season, null),
        };

    public static MonthOfYear ToMonthOfYear(this DateOnly dateOnly) => (MonthOfYear)dateOnly.Month;

    public static MonthOfYear ToMonthOfYear(this DateTime dateTime) => (MonthOfYear)dateTime.Month;

    public static int GetDaysInMonth(this MonthOfYear month, bool isLeapYear = false)
    {
        var year = isLeapYear ? 2024 : 2023;
        return DateTime.DaysInMonth(year, (int)month);
    }

    public static MonthOfYear GetNextMonth(this MonthOfYear month)
        => (MonthOfYear)(((byte)month % Constant.MonthOfYearCount) + 1);

    public static MonthOfYear GetLastMonth(this MonthOfYear month)
        => (MonthOfYear)(((byte)month - 2 + Constant.MonthOfYearCount) % Constant.MonthOfYearCount + 1);

    public static IEnumerable<MonthOfYear> GetNextMonthsUntil(this MonthOfYear month, MonthOfYear target)
    {
        var current = month.GetNextMonth();
        while (current != target)
        {
            yield return current;
            current = current.GetNextMonth();
        }
    }

    public static IEnumerable<MonthOfYear> GetNextMonthsUntilInclusive(this MonthOfYear month, MonthOfYear target)
        => month.GetNextMonthsUntil(target).Append(target);

    public static IEnumerable<MonthOfYear> GetMonthsUntil(this MonthOfYear month, MonthOfYear target)
        => month.GetNextMonthsUntil(target).Prepend(month);

    public static IEnumerable<MonthOfYear> GetAllNextMonths(this MonthOfYear month)
        => month.GetNextMonthsUntilInclusive(month);

    public static IEnumerable<MonthOfYear> GetLastMonthsSince(this MonthOfYear month, MonthOfYear target)
    {
        var current = month.GetLastMonth();
        while (current != target)
        {
            yield return current;
            current = current.GetLastMonth();
        }
    }

    public static IEnumerable<MonthOfYear> GetLastMonthsSinceInclusive(this MonthOfYear month, MonthOfYear target)
        => month.GetLastMonthsSince(target).Append(target);

    public static IEnumerable<MonthOfYear> GetMonthsSince(this MonthOfYear month, MonthOfYear target)
        => month.GetLastMonthsSince(target).Prepend(month);

    public static IEnumerable<MonthOfYear> GetAllLastMonths(this MonthOfYear month)
        => month.GetLastMonthsSinceInclusive(month);

    public static byte CountMonthsUntilNext(this MonthOfYear current, MonthOfYear target)
    {
        byte cur = current.GetIndex();
        byte dest = target.GetIndex();

        byte offset = cur < dest
                    ? (byte)(dest - cur)
                    : (byte)(Constant.MonthOfYearCount - cur + dest);

        return offset;
    }

    public static byte CountMonthsSinceLast(this MonthOfYear current, MonthOfYear target)
    {
        byte cur = current.GetIndex();
        byte dest = target.GetIndex();

        byte offset = cur > dest
                    ? (byte)(cur - dest)
                    : (byte)(cur + Constant.MonthOfYearCount - dest);

        return offset;
    }

    public static byte CountMonthsUntilNext(this MonthOfYear current, SeasonOfYear target)
        => current.CountMonthsUntilNext(target.GetMonths().Earliest());

    public static byte CountMonthsSinceLast(this MonthOfYear current, SeasonOfYear target)
        => current.CountMonthsSinceLast(target.GetMonths().Latest());

    public static byte CountMonthsUntilNext(this MonthOfYear current, QuarterOfYear target)
        => current.CountMonthsUntilNext(target.GetMonths().Earliest());

    public static byte CountMonthsSinceLast(this MonthOfYear current, QuarterOfYear target)
        => current.CountMonthsSinceLast(target.GetMonths().Latest());

    public static byte CountMonthsUntilNextYear(this MonthOfYear current)
        => current.CountMonthsUntilNext(MonthOfYear.January);

    public static byte CountMonthsSinceLastYear(this MonthOfYear current)
        => current.CountMonthsSinceLast(MonthOfYear.December);

    public static MonthOfYear? EarliestOrDefault(this IEnumerable<MonthOfYear> months)
        => months.Any() ? months.Min() : null;

    public static MonthOfYear Earliest(this IEnumerable<MonthOfYear> months)
        => months.EarliestOrDefault() ?? throw new ArgumentException("Could not find earliest month", nameof(months));

    public static MonthOfYear? LatestOrDefault(this IEnumerable<MonthOfYear> months)
        => months.Any() ? months.Max() : null;

    public static MonthOfYear Latest(this IEnumerable<MonthOfYear> months)
        => months.LatestOrDefault() ?? throw new ArgumentException("Could not find latest month", nameof(months));
}
