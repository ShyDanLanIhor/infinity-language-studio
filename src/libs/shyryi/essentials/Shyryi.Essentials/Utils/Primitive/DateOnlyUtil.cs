using Shyryi.Essentials.Enums;

namespace Shyryi.Essentials.Utils.Primitive;

public static class DateOnlyUtil
{
    public static DateOnly GetNext(this DateOnly dateOnly, DayOfWeek dayOfWeek)
        => dateOnly.AddDays(dateOnly.DayOfWeek.CountDaysUntilNext(dayOfWeek));

    public static DateOnly GetPrevious(this DateOnly dateOnly, DayOfWeek dayOfWeek)
        => dateOnly.AddDays(-dateOnly.DayOfWeek.CountDaysSinceLast(dayOfWeek));

    public static DateOnly GetNext(this DateOnly dateOnly, MonthOfYear monthOfYear)
        => dateOnly.AddMonths(dateOnly.ToMonthOfYear().CountMonthsUntilNext(monthOfYear));

    public static DateOnly GetPrevious(this DateOnly dateOnly, MonthOfYear monthOfYear)
        => dateOnly.AddMonths(-dateOnly.ToMonthOfYear().CountMonthsSinceLast(monthOfYear));

    public static DateOnly GetWeekStart(this DateOnly dateOnly)
        => dateOnly.DayOfWeek is DayOfWeekUtil.Constant.StartDayOfWeek
         ? dateOnly : GetPrevious(dateOnly, DayOfWeekUtil.Constant.StartDayOfWeek);

    public static DateOnly GetWeekEnd(this DateOnly dateOnly)
        => dateOnly.DayOfWeek is DayOfWeekUtil.Constant.EndDayOfWeek
         ? dateOnly : GetNext(dateOnly, DayOfWeekUtil.Constant.EndDayOfWeek);

    public static DateOnly GetMonthStart(this DateOnly dateOnly)
        => new DateOnly(dateOnly.Year, dateOnly.Month, 1);

    public static DateOnly GetMonthEnd(this DateOnly dateOnly)
        => new DateOnly(dateOnly.Year, dateOnly.Month + 1, 1).AddDays(-1);

    public static DateOnly GetSeasonStart(this DateOnly dateOnly)
    {
        var season = dateOnly.ToSeasonOfYear();
        var months = season.GetMonths();
        var month = months.Earliest();
        var monthIndex = month.GetIndex();

        return new DateOnly(dateOnly.Year, monthIndex, dateOnly.Day);
    }

    public static DateOnly GetSeasonEnd(this DateOnly dateOnly)
    {
        var season = dateOnly.ToSeasonOfYear();
        var months = season.GetMonths();
        var month = months.Latest();
        var monthIndex = month.GetIndex();

        return new DateOnly(dateOnly.Year, monthIndex, dateOnly.Day);
    }

    public static DateOnly GetQuarterStart(this DateOnly dateOnly)
    {
        var quarter = dateOnly.ToQuarterOfYear();
        var months = quarter.GetMonths();
        var month = months.Earliest();
        var monthIndex = month.GetIndex();

        return new DateOnly(dateOnly.Year, monthIndex, dateOnly.Day);
    }

    public static DateOnly GetQuarterEnd(this DateOnly dateOnly)
    {
        var quarter = dateOnly.ToQuarterOfYear();
        var months = quarter.GetMonths();
        var month = months.Latest();
        var monthIndex = month.GetIndex();

        return new DateOnly(dateOnly.Year, monthIndex, dateOnly.Day);
    }

    public static DateOnly GetYearStart(this DateOnly dateOnly)
        => new DateOnly(dateOnly.Year, 1, 1);

    public static DateOnly GetYearEnd(this DateOnly dateOnly)
        => new DateOnly(dateOnly.Year + 1, 1, 1).AddDays(-1);

    public static int CountDaysInSeason(this DateOnly dateOnly)
    {
        var currentMonth = dateOnly.ToMonthOfYear();
        var season = dateOnly.ToSeasonOfYear();
        var months = season.GetMonths();

        var days = months.Sum(month =>
        {
            var year = dateOnly.Year;
            if (season is SeasonOfYear.Winter)
            {
                if (currentMonth is MonthOfYear.December && month is MonthOfYear.January or MonthOfYear.February)
                {
                    year += 1;
                }
                else if (currentMonth is MonthOfYear.January or MonthOfYear.February && month is MonthOfYear.December)
                {
                    year -= 1;
                }
            }

            var monthIndex = month.GetIndex();

            return DateTime.DaysInMonth(year, monthIndex);
        });

        return days;
    }

    public static int CountDaysInQuarter(this DateOnly dateOnly)
    {
        var quarter = dateOnly.ToQuarterOfYear();
        var months = quarter.GetMonths();

        var days = months.Sum(month => DateTime.DaysInMonth(dateOnly.Year, month.GetIndex()));

        return days;
    }

    public static int CountDaysInMonth(this DateOnly dateOnly) => DateTime.DaysInMonth(dateOnly.Year, dateOnly.Month);

    public static DateOnly ToDateOnly(this DateTime dateTime) => DateOnly.FromDateTime(dateTime);
}
