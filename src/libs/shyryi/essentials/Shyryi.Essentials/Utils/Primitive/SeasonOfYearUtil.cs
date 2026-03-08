using Shyryi.Essentials.Enums;

namespace Shyryi.Essentials.Utils.Primitive;

public static class SeasonOfYearUtil
{
    public static class Constant
    {
        public const byte SeasonOfYearCount = 4;
        public const byte MonthsInSeasonCount = 3;
    }

    public static class MonthsOfYearFor
    {
        public static readonly MonthOfYear[] Winter =
        {
            MonthOfYear.December,
            MonthOfYear.January,
            MonthOfYear.February,
        };

        public static readonly MonthOfYear[] Spring =
        {
            MonthOfYear.March,
            MonthOfYear.April,
            MonthOfYear.May,
        };

        public static readonly MonthOfYear[] Summer =
        {
            MonthOfYear.June,
            MonthOfYear.July,
            MonthOfYear.August,
        };

        public static readonly MonthOfYear[] Autumn =
        {
            MonthOfYear.September,
            MonthOfYear.October,
            MonthOfYear.November,
        };
    }

    public static byte GetIndex(this SeasonOfYear season) => (byte)season;

    public static SeasonOfYear ToSeasonOfYear(this MonthOfYear month)
    {
        if (MonthsOfYearFor.Winter.Contains(month)) return SeasonOfYear.Winter;
        if (MonthsOfYearFor.Spring.Contains(month)) return SeasonOfYear.Spring;
        if (MonthsOfYearFor.Summer.Contains(month)) return SeasonOfYear.Summer;
        if (MonthsOfYearFor.Autumn.Contains(month)) return SeasonOfYear.Autumn;

        throw new ArgumentOutOfRangeException(nameof(month), month, null);
    }

    public static SeasonOfYear ToSeasonOfYear(this DateOnly dateOnly) => ToSeasonOfYear(dateOnly.ToMonthOfYear());

    public static SeasonOfYear ToSeasonOfYear(this DateTime dateTime) => ToSeasonOfYear(dateTime.ToMonthOfYear());

    public static SeasonOfYear GetNextSeason(this SeasonOfYear season)
        => (SeasonOfYear)(((byte)season % Constant.SeasonOfYearCount) + 1);

    public static SeasonOfYear GetLastSeason(this SeasonOfYear season)
        => (SeasonOfYear)(((byte)season - 2 + Constant.SeasonOfYearCount) % Constant.SeasonOfYearCount + 1);

    public static IEnumerable<SeasonOfYear> GetNextSeasonsUntil(this SeasonOfYear season, SeasonOfYear target)
    {
        var current = season.GetNextSeason();
        while (current != target)
        {
            yield return current;
            current = current.GetNextSeason();
        }
    }

    public static IEnumerable<SeasonOfYear> GetNextSeasonsUntilInclusive(this SeasonOfYear season, SeasonOfYear target)
        => season.GetNextSeasonsUntil(target).Append(target);

    public static IEnumerable<SeasonOfYear> GetSeasonsUntil(this SeasonOfYear season, SeasonOfYear target)
        => season.GetNextSeasonsUntil(target).Prepend(season);

    public static IEnumerable<SeasonOfYear> GetAllNextSeasons(this SeasonOfYear season)
        => season.GetNextSeasonsUntilInclusive(season);

    public static IEnumerable<SeasonOfYear> GetLastSeasonsSince(this SeasonOfYear season, SeasonOfYear target)
    {
        var current = season.GetLastSeason();
        while (current != target)
        {
            yield return current;
            current = current.GetLastSeason();
        }
    }

    public static IEnumerable<SeasonOfYear> GetLastSeasonsSinceInclusive(this SeasonOfYear season, SeasonOfYear target)
        => season.GetLastSeasonsSince(target).Append(target);

    public static IEnumerable<SeasonOfYear> GetSeasonsSince(this SeasonOfYear season, SeasonOfYear target)
        => season.GetLastSeasonsSince(target).Prepend(season);

    public static IEnumerable<SeasonOfYear> GetAllLastSeasons(this SeasonOfYear season)
        => season.GetLastSeasonsSinceInclusive(season);

    public static byte CountSeasonsUntilNext(this SeasonOfYear current, SeasonOfYear target)
    {
        byte cur = current.GetIndex();
        byte dest = target.GetIndex();

        byte offset = cur < dest
                    ? (byte)(dest - cur)
                    : (byte)(Constant.SeasonOfYearCount - cur + dest);

        return offset;
    }

    public static byte CountSeasonsSinceLast(this SeasonOfYear current, SeasonOfYear target)
    {
        byte cur = current.GetIndex();
        byte dest = target.GetIndex();

        byte offset = cur > dest
                    ? (byte)(cur - dest)
                    : (byte)(cur + Constant.SeasonOfYearCount - dest);

        return offset;
    }
}
