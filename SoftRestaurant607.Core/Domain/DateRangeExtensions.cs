namespace SoftRestaurant607.Core.Domain;

public static class DateRangeExtensions
{
    public static QueryDateRange ToInclusiveDayRange(DateTime from, DateTime to)
    {
        var fromDate = from.Date;
        var toDate = to.Date;

        if (fromDate > toDate)
        {
            throw new ArgumentException("La fecha desde no puede ser mayor que la fecha hasta.");
        }

        return new QueryDateRange(fromDate, toDate.AddDays(1));
    }
}
