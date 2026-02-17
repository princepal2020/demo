namespace BlazorDemoWithApi.Client
{
    public static class SortExtensions
    {
        public static IEnumerable<T> OrderByDynamic<T>(this IEnumerable<T> source, string column, bool asc)
        {
            var prop = typeof(T).GetProperty(column);
            return asc ? source.OrderBy(x => prop.GetValue(x))
                       : source.OrderByDescending(x => prop.GetValue(x));
        }
    }
}
