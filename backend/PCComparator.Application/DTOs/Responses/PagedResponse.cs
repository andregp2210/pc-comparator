namespace PCComparator.Application.DTOs.Responses;

public record PagedResponse<T>
{
    public bool Success { get; init; } = true;
    public IEnumerable<T> Data { get; init; } = Array.Empty<T>();
    public PaginationMetadata Pagination { get; init; } = null!;
    public ApiMeta Meta { get; init; } = new() { Timestamp = DateTime.UtcNow };

    public static PagedResponse<T> CreateSuccess(
        IEnumerable<T> data,
        int page,
        int pageSize,
        int totalItems)
    {
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        return new PagedResponse<T>
        {
            Success = true,
            Data = data,
            Pagination = new PaginationMetadata(
                Page: page,
                PageSize: pageSize,
                TotalItems: totalItems,
                TotalPages: totalPages,
                HasNextPage: page < totalPages,
                HasPreviousPage: page > 1
            ),
            Meta = new ApiMeta { Timestamp = DateTime.UtcNow }
        };
    }
}

public record PaginationMetadata(
    int Page,
    int PageSize,
    int TotalItems,
    int TotalPages,
    bool HasNextPage,
    bool HasPreviousPage
);
