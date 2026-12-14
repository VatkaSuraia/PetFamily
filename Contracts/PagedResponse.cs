namespace Contracts;

public sealed record PagedResponse<T>(
    IReadOnlyList<T> Elements,
    int Total,
    int Page,
    int PageSize);