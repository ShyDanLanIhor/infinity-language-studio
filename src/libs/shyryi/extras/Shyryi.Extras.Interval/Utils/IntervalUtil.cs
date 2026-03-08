using Shyryi.Extras.Interval.Enums;
using Shyryi.Extras.Interval.Impl;
using Shyryi.Extras.Interval.Interfaces;

namespace Shyryi.Extras.Interval.Utils;

public static class IntervalUtil
{
    public static IntervalBase<TStartEnd>.ContainsState Contains<TStartEnd>(this IntervalBase<TStartEnd> interval)
        where TStartEnd : IComparable<TStartEnd>
        => new IntervalBase<TStartEnd>.ContainsState(interval);

    public static bool Contains<TStartEnd>(this IntervalBase<TStartEnd> interval, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => interval.Contains().Inclusive().Start(startEnd);

    public static bool ContainsAll<TStartEnd>(this IntervalBase<TStartEnd> interval, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => interval.Contains(startEnd));

    public static bool ContainsAll<TStartEnd>(this IntervalBase<TStartEnd> interval, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => interval.Contains(startEnd));

    public static bool ContainsAny<TStartEnd>(this IntervalBase<TStartEnd> interval, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => interval.Contains(startEnd));

    public static bool ContainsAny<TStartEnd>(this IntervalBase<TStartEnd> interval, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => interval.Contains(startEnd));

    public static IntervalBase<TStartEnd>.ContainsState.ExclusiveState Exclusive<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState contains)
        where TStartEnd : IComparable<TStartEnd>
        => new IntervalBase<TStartEnd>.ContainsState.ExclusiveState(contains.Interval);

    public static bool Borders<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => exclusive.Interval.HasWithin(startEnd, BorderInclusion.Borders, BoundaryType.Exclusive);

    public static bool BordersAll<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => exclusive.Borders(startEnd));

    public static bool BordersAll<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => exclusive.Borders(startEnd));

    public static bool BordersAny<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => exclusive.Borders(startEnd));

    public static bool BordersAny<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => exclusive.Borders(startEnd));

    public static bool Start<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => exclusive.Interval.HasWithin(startEnd, BorderInclusion.Start, BoundaryType.Exclusive);

    public static bool StartAll<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => exclusive.Start(startEnd));

    public static bool StartAll<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => exclusive.Start(startEnd));

    public static bool StartAny<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => exclusive.Start(startEnd));

    public static bool StartAny<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => exclusive.Start(startEnd));

    public static bool End<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => exclusive.Interval.HasWithin(startEnd, BorderInclusion.End, BoundaryType.Exclusive);

    public static bool EndAll<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => exclusive.End(startEnd));

    public static bool EndAll<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => exclusive.End(startEnd));

    public static bool EndAny<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => exclusive.End(startEnd));

    public static bool EndAny<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.ExclusiveState exclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => exclusive.End(startEnd));

    public static IntervalBase<TStartEnd>.ContainsState.InclusiveState Inclusive<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState contains)
        where TStartEnd : IComparable<TStartEnd>
        => new IntervalBase<TStartEnd>.ContainsState.InclusiveState(contains.Interval);

    public static bool Borders<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => inclusive.Interval.HasWithin(startEnd, BorderInclusion.Borders, BoundaryType.Inclusive);

    public static bool BordersAll<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => inclusive.Borders(startEnd));

    public static bool BordersAll<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => inclusive.Borders(startEnd));

    public static bool BordersAny<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => inclusive.Borders(startEnd));

    public static bool BordersAny<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => inclusive.Borders(startEnd));

    public static bool Start<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => inclusive.Interval.HasWithin(startEnd, BorderInclusion.Start, BoundaryType.Inclusive);

    public static bool StartAll<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => inclusive.Start(startEnd));

    public static bool StartAll<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => inclusive.Start(startEnd));

    public static bool StartAny<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => inclusive.Start(startEnd));

    public static bool StartAny<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => inclusive.Start(startEnd));

    public static bool End<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => inclusive.Interval.HasWithin(startEnd, BorderInclusion.End, BoundaryType.Inclusive);

    public static bool EndAll<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => inclusive.Start(startEnd));

    public static bool EndAll<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => inclusive.Start(startEnd));

    public static bool EndAny<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => inclusive.Start(startEnd));

    public static bool EndAny<TStartEnd>(this IntervalBase<TStartEnd>.ContainsState.InclusiveState inclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => inclusive.Start(startEnd));

    public static IntervalBase<TStartEnd>.ExcludesState Excludes<TStartEnd>(this IntervalBase<TStartEnd> interval)
        where TStartEnd : IComparable<TStartEnd>
        => new IntervalBase<TStartEnd>.ExcludesState(interval);

    public static bool Excludes<TStartEnd>(this IntervalBase<TStartEnd> interval, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => interval.Excludes().Inclusive().Start(startEnd);

    public static bool ExcludesAll<TStartEnd>(this IntervalBase<TStartEnd> interval, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => interval.Excludes(startEnd));

    public static bool ExcludesAll<TStartEnd>(this IntervalBase<TStartEnd> interval, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => interval.Excludes(startEnd));

    public static bool ExcludesAny<TStartEnd>(this IntervalBase<TStartEnd> interval, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => interval.Excludes(startEnd));

    public static bool ExcludesAny<TStartEnd>(this IntervalBase<TStartEnd> interval, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => interval.Excludes(startEnd));

    public static IntervalBase<TStartEnd>.ExcludesState.ExclusiveState Exclusive<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState contains)
        where TStartEnd : IComparable<TStartEnd>
        => new IntervalBase<TStartEnd>.ExcludesState.ExclusiveState(contains.Interval);

    public static bool Borders<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => !exclusive.Interval.HasWithin(startEnd, BorderInclusion.Borders, BoundaryType.Exclusive);

    public static bool BordersAll<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => exclusive.Borders(startEnd));

    public static bool BordersAll<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => exclusive.Borders(startEnd));

    public static bool BordersAny<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => exclusive.Borders(startEnd));

    public static bool BordersAny<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => exclusive.Borders(startEnd));

    public static bool Start<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => !exclusive.Interval.HasWithin(startEnd, BorderInclusion.Start, BoundaryType.Exclusive);

    public static bool StartAll<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => exclusive.Start(startEnd));

    public static bool StartAll<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => exclusive.Start(startEnd));

    public static bool StartAny<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => exclusive.Start(startEnd));

    public static bool StartAny<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => exclusive.Start(startEnd));

    public static bool End<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => !exclusive.Interval.HasWithin(startEnd, BorderInclusion.End, BoundaryType.Exclusive);

    public static bool EndAll<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => exclusive.End(startEnd));

    public static bool EndAll<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => exclusive.End(startEnd));

    public static bool EndAny<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => exclusive.End(startEnd));

    public static bool EndAny<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.ExclusiveState exclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => exclusive.End(startEnd));

    public static IntervalBase<TStartEnd>.ExcludesState.InclusiveState Inclusive<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState contains)
        where TStartEnd : IComparable<TStartEnd>
        => new IntervalBase<TStartEnd>.ExcludesState.InclusiveState(contains.Interval);

    public static bool Borders<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => !inclusive.Interval.HasWithin(startEnd, BorderInclusion.Borders, BoundaryType.Inclusive);

    public static bool BordersAll<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => inclusive.Borders(startEnd));

    public static bool BordersAll<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => inclusive.Borders(startEnd));

    public static bool BordersAny<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => inclusive.Borders(startEnd));

    public static bool BordersAny<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => inclusive.Borders(startEnd));

    public static bool Start<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => !inclusive.Interval.HasWithin(startEnd, BorderInclusion.Start, BoundaryType.Inclusive);

    public static bool StartAll<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => inclusive.Start(startEnd));

    public static bool StartAll<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => inclusive.Start(startEnd));

    public static bool StartAny<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => inclusive.Start(startEnd));

    public static bool StartAny<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => inclusive.Start(startEnd));

    public static bool End<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, TStartEnd startEnd)
        where TStartEnd : IComparable<TStartEnd>
        => !inclusive.Interval.HasWithin(startEnd, BorderInclusion.End, BoundaryType.Inclusive);

    public static bool EndAll<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => inclusive.Start(startEnd));

    public static bool EndAll<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.All(startEnd => inclusive.Start(startEnd));

    public static bool EndAny<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, params TStartEnd[] startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => inclusive.Start(startEnd));

    public static bool EndAny<TStartEnd>(this IntervalBase<TStartEnd>.ExcludesState.InclusiveState inclusive, IEnumerable<TStartEnd> startEnds)
        where TStartEnd : IComparable<TStartEnd>
        => startEnds.Any(startEnd => inclusive.Start(startEnd));

    public static bool HasWithin<TStartEnd>(this IInterval<TStartEnd> interval, TStartEnd startEnd, BorderInclusion inclusion, BoundaryType boundary)
        where TStartEnd : IComparable<TStartEnd>
    {
        var start = interval.GetInclusiveStart().CompareTo(startEnd);
        var end = interval.GetInclusiveEnd().CompareTo(startEnd);

        var inIntervalStart = false;
        var inIntervalEnd = false;

        switch (inclusion)
        {
            case BorderInclusion.Start:
                {
                    switch (boundary)
                    {
                        case BoundaryType.Inclusive:
                            {
                                inIntervalStart = start <= 0;
                                inIntervalEnd = end > 0;
                            }
                            break;
                        case BoundaryType.Exclusive:
                            {
                                inIntervalStart = start < 0;
                                inIntervalEnd = end >= 0;
                            }
                            break;
                        default:
                            return false;
                    }
                }
                break;
            case BorderInclusion.End:
                {
                    switch (boundary)
                    {
                        case BoundaryType.Inclusive:
                            {
                                inIntervalStart = start < 0;
                                inIntervalEnd = end >= 0;
                            }
                            break;
                        case BoundaryType.Exclusive:
                            {
                                inIntervalStart = start <= 0;
                                inIntervalEnd = end > 0;
                            }
                            break;
                        default:
                            return false;
                    }
                }
                break;
            case BorderInclusion.Borders:
                {
                    switch (boundary)
                    {
                        case BoundaryType.Inclusive:
                            {
                                inIntervalStart = start <= 0;
                                inIntervalEnd = end >= 0;
                            }
                            break;
                        case BoundaryType.Exclusive:
                            {
                                inIntervalStart = start < 0;
                                inIntervalEnd = end > 0;
                            }
                            break;
                        default:
                            return false;
                    }
                }
                break;
            default:
                return false;
        }

        return inIntervalStart && inIntervalEnd;
    }
}
