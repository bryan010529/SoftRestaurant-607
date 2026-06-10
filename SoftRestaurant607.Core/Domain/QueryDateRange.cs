namespace SoftRestaurant607.Core.Domain;

public sealed class QueryDateRange
{
    public QueryDateRange(DateTime fromInclusive, DateTime toExclusive)
    {
        FromInclusive = fromInclusive;
        ToExclusive = toExclusive;
    }

    public DateTime FromInclusive { get; }

    public DateTime ToExclusive { get; }
}
