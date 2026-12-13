using System.ComponentModel;

namespace MiniCrm.Application.Common;

[Description("A page of results.")]
public sealed record PagedResult<T>(
    [property: Description("Items in this page.")] IReadOnlyList<T> Items,
    [property: Description("Page number, starting at 1.")] int Page,
    [property: Description("Maximum number of items per page.")] int PageSize,
    [property: Description("Number of items in all pages.")] int TotalCount)
{
    public PagedResult<TOut> Map<TOut>(Func<T, TOut> map) => new([.. Items.Select(map)], Page, PageSize, TotalCount);
}

public static class Paging
{
    public const int MaxPageSize = 100;
    public const int MaxPage = int.MaxValue / MaxPageSize;

    public static (int Page, int PageSize) Normalize(int page, int pageSize) =>
        (Math.Clamp(page, 1, MaxPage), Math.Clamp(pageSize, 1, MaxPageSize));
}
