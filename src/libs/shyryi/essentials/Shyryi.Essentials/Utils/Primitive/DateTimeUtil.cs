using Shyryi.Essentials.Enums;

namespace Shyryi.Essentials.Utils.Primitive;

public static class DateTimeUtil
{
    public static DateTime GetNext(this DateTime dateTime, DayOfWeek dayOfWeek)
        => dateTime.AddDays(dateTime.DayOfWeek.CountDaysUntilNext(dayOfWeek));

    public static DateTime GetPrevious(this DateTime dateTime, DayOfWeek dayOfWeek)
        => dateTime.AddDays(-dateTime.DayOfWeek.CountDaysSinceLast(dayOfWeek));

    public static DateTime GetNext(this DateTime dateTime, MonthOfYear monthOfYear)
        => dateTime.AddMonths(dateTime.ToMonthOfYear().CountMonthsUntilNext(monthOfYear));

    public static DateTime GetPrevious(this DateTime dateTime, MonthOfYear monthOfYear)
        => dateTime.AddMonths(-dateTime.ToMonthOfYear().CountMonthsSinceLast(monthOfYear));

    public static DateTime GetNext(this DateTime dateTime, SeasonOfYear seasonOfYear)
        => dateTime.AddMonths(dateTime.ToSeasonOfYear().CountSeasonsUntilNext(seasonOfYear) * SeasonOfYearUtil.Constant.MonthsInSeasonCount);

    public static DateTime GetPrevious(this DateTime dateTime, SeasonOfYear seasonOfYear)
        => dateTime.AddMonths(-dateTime.ToSeasonOfYear().CountSeasonsSinceLast(seasonOfYear) * SeasonOfYearUtil.Constant.MonthsInSeasonCount);

    public static DateTime GetNext(this DateTime dateTime, QuarterOfYear quarterOfYear)
        => dateTime.AddMonths(dateTime.ToQuarterOfYear().CountQuartersUntilNext(quarterOfYear) * QuarterOfYearUtil.Constant.MonthsInQuarterCount);

    public static DateTime GetPrevious(this DateTime dateTime, QuarterOfYear quarterOfYear)
        => dateTime.AddMonths(-dateTime.ToQuarterOfYear().CountQuartersSinceLast(quarterOfYear) * QuarterOfYearUtil.Constant.MonthsInQuarterCount);

    public static DateTime GetWeekStart(this DateTime dateTime)
        => dateTime.DayOfWeek is DayOfWeekUtil.Constant.StartDayOfWeek
         ? dateTime : GetPrevious(dateTime, DayOfWeekUtil.Constant.StartDayOfWeek);

    public static DateTime GetWeekEnd(this DateTime dateTime)
        => dateTime.DayOfWeek is DayOfWeekUtil.Constant.EndDayOfWeek
         ? dateTime : GetNext(dateTime, DayOfWeekUtil.Constant.EndDayOfWeek);

    public static DateTime GetMonthStart(this DateTime dateTime)
        => new DateTime(dateTime.Year, dateTime.Month, 1, dateTime.Hour, dateTime.Minute, dateTime.Second);

    public static DateTime GetMonthEnd(this DateTime dateTime)
        => new DateTime(dateTime.Year, dateTime.Month + 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second).AddDays(-1);

    public static DateTime GetSeasonStart(this DateTime dateTime)
    {
        var season = dateTime.ToSeasonOfYear();
        var months = season.GetMonths();
        var month = months.Earliest();
        var monthIndex = month.GetIndex();

        return new DateTime(dateTime.Year, monthIndex, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
    }

    public static DateTime GetSeasonEnd(this DateTime dateTime)
    {
        var season = dateTime.ToSeasonOfYear();
        var months = season.GetMonths();
        var month = months.Latest();
        var monthIndex = month.GetIndex();

        return new DateTime(dateTime.Year, monthIndex, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
    }

    public static DateTime GetQuarterStart(this DateTime dateTime)
    {
        var quarter = dateTime.ToQuarterOfYear();
        var months = quarter.GetMonths();
        var month = months.Earliest();
        var monthIndex = month.GetIndex();

        return new DateTime(dateTime.Year, monthIndex, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
    }

    public static DateTime GetQuarterEnd(this DateTime dateTime)
    {
        var quarter = dateTime.ToQuarterOfYear();
        var months = quarter.GetMonths();
        var month = months.Latest();
        var monthIndex = month.GetIndex();

        return new DateTime(dateTime.Year, monthIndex, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second);
    }

    public static DateTime GetYearStart(this DateTime dateTime)
        => new DateTime(dateTime.Year, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second);

    public static DateTime GetYearEnd(this DateTime dateTime)
        => new DateTime(dateTime.Year + 1, 1, 1, dateTime.Hour, dateTime.Minute, dateTime.Second).AddDays(-1);

    public static int CountDaysInMonth(this DateTime dateTime) => DateTime.DaysInMonth(dateTime.Year, dateTime.Month);

    public static int CountDaysInSeason(this DateTime dateTime)
    {
        var currentMonth = dateTime.ToMonthOfYear();
        var season = dateTime.ToSeasonOfYear();
        var months = season.GetMonths();

        var days = months.Sum(month =>
                         {
                             var year = dateTime.Year;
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

    public static int CountDaysInQuarter(this DateTime dateTime)
    {
        var quarter = dateTime.ToQuarterOfYear();
        var months = quarter.GetMonths();

        var days = months.Sum(month => DateTime.DaysInMonth(dateTime.Year, month.GetIndex()));

        return days;
    }

    public static DateTime ToDateTime(this DateOnly dateOnly) => dateOnly.ToDateTime(TimeOnly.MinValue);
}
