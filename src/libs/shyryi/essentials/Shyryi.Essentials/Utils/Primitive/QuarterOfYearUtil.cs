using Shyryi.Essentials.Enums;

namespace Shyryi.Essentials.Utils.Primitive;

public static class QuarterOfYearUtil
{
    public static class Constant
    {
        public const byte QuarterOfYearCount = 4;
        public const byte MonthsInQuarterCount = 3;
    }

    public static class MonthsOfYearFor
    {
        public static readonly MonthOfYear[] FirstQuarter =
        {
            MonthOfYear.January,
            MonthOfYear.February,
            MonthOfYear.March,
        };

        public static readonly MonthOfYear[] SecondQuarter =
        {
            MonthOfYear.April,
            MonthOfYear.May,
            MonthOfYear.June,
        };

        public static readonly MonthOfYear[] ThirdQuarter =
        {
            MonthOfYear.July,
            MonthOfYear.August,
            MonthOfYear.September,
        };

        public static readonly MonthOfYear[] FourthQuarter =
        {
            MonthOfYear.October,
            MonthOfYear.November,
            MonthOfYear.December,
        };
    }

    public static byte GetIndex(this QuarterOfYear quarter) => (byte)quarter;

    public static QuarterOfYear ToQuarterOfYear(this MonthOfYear month)
    {
        if (MonthsOfYearFor.FirstQuarter.Contains(month)) return QuarterOfYear.FirstQuarter;
        if (MonthsOfYearFor.SecondQuarter.Contains(month)) return QuarterOfYear.SecondQuarter;
        if (MonthsOfYearFor.ThirdQuarter.Contains(month)) return QuarterOfYear.ThirdQuarter;
        if (MonthsOfYearFor.FourthQuarter.Contains(month)) return QuarterOfYear.FourthQuarter;

        throw new ArgumentOutOfRangeException(nameof(month), month, null);
    }

    public static QuarterOfYear ToQuarterOfYear(this DateOnly dateOnly) => ToQuarterOfYear(dateOnly.ToMonthOfYear());

    public static QuarterOfYear ToQuarterOfYear(this DateTime dateTime) => ToQuarterOfYear(dateTime.ToMonthOfYear());

    public static QuarterOfYear GetNextQuarter(this QuarterOfYear quarter)
        => (QuarterOfYear)(((byte)quarter % Constant.QuarterOfYearCount) + 1);

    public static QuarterOfYear GetLastQuarter(this QuarterOfYear quarter)
        => (QuarterOfYear)(((byte)quarter - 2 + Constant.QuarterOfYearCount) % Constant.QuarterOfYearCount + 1);

    public static IEnumerable<QuarterOfYear> GetNextQuartersUntil(this QuarterOfYear quarter, QuarterOfYear target)
    {
        var current = quarter.GetNextQuarter();
        while (current != target)
        {
            yield return current;
            current = current.GetNextQuarter();
        }
    }

    public static IEnumerable<QuarterOfYear> GetNextQuartersUntilInclusive(this QuarterOfYear quarter, QuarterOfYear target)
        => quarter.GetNextQuartersUntil(target).Append(target);

    public static IEnumerable<QuarterOfYear> GetQuartersUntil(this QuarterOfYear quarter, QuarterOfYear target)
        => quarter.GetNextQuartersUntil(target).Prepend(quarter);

    public static IEnumerable<QuarterOfYear> GetAllNextQuarters(this QuarterOfYear quarter)
        => quarter.GetNextQuartersUntilInclusive(quarter);

    public static IEnumerable<QuarterOfYear> GetLastQuartersSince(this QuarterOfYear quarter, QuarterOfYear target)
    {
        var current = quarter.GetLastQuarter();
        while (current != target)
        {
            yield return current;
            current = current.GetLastQuarter();
        }
    }

    public static IEnumerable<QuarterOfYear> GetLastQuartersSinceInclusive(this QuarterOfYear quarter, QuarterOfYear target)
        => quarter.GetLastQuartersSince(target).Append(target);

    public static IEnumerable<QuarterOfYear> GetQuartersSince(this QuarterOfYear quarter, QuarterOfYear target)
        => quarter.GetLastQuartersSince(target).Prepend(quarter);

    public static IEnumerable<QuarterOfYear> GetAllLastQuarters(this QuarterOfYear quarter)
        => quarter.GetLastQuartersSinceInclusive(quarter);

    public static byte CountQuartersUntilNext(this QuarterOfYear current, QuarterOfYear target)
    {
        byte cur = current.GetIndex();
        byte dest = target.GetIndex();

        byte offset = cur < dest
                    ? (byte)(dest - cur)
                    : (byte)(Constant.QuarterOfYearCount - cur + dest);

        return offset;
    }

    public static byte CountQuartersSinceLast(this QuarterOfYear current, QuarterOfYear target)
    {
        byte cur = current.GetIndex();
        byte dest = target.GetIndex();

        byte offset = cur > dest
                    ? (byte)(cur - dest)
                    : (byte)(cur + Constant.QuarterOfYearCount - dest);

        return offset;
    }

    public static QuarterOfYear? EarliestOrDefault(this IEnumerable<QuarterOfYear> quarters)
        => quarters.Any() ? quarters.Min() : null;

    public static QuarterOfYear Earliest(this IEnumerable<QuarterOfYear> quarters)
        => quarters.EarliestOrDefault() ?? throw new ArgumentException("Could not find earliest quarter", nameof(quarters));

    public static QuarterOfYear? LatestOrDefault(this IEnumerable<QuarterOfYear> quarters)
        => quarters.Any() ? quarters.Max() : null;

    public static QuarterOfYear Latest(this IEnumerable<QuarterOfYear> quarters)
        => quarters.LatestOrDefault() ?? throw new ArgumentException("Could not find latest quarter", nameof(quarters));
}
