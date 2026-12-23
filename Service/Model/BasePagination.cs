namespace Service.Model
{
    /// <summary>Shared zero-based pagination values for service queries.</summary>
    public sealed class BasePagination
    {
        public int PageIndex { get; init; }
        public int PageSize { get; init; }
        public int TotalCount { get; init; }
        public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);

        public static BasePagination From<T>(BaseParameter<T> parameter, int totalCount) => new()
        {
            PageIndex = Math.Max(0, parameter.PageIndex ?? parameter.Page ?? 0),
            PageSize = Math.Clamp(parameter.PageSize ?? 20, 1, 500),
            TotalCount = Math.Max(0, totalCount)
        };
    }
}
