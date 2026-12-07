using Microsoft.EntityFrameworkCore;
using MyApi.DTOs.Common.Pagination;

namespace MyApi.Services.Common.Pagination;

public class PaginationService : IPaginationService
{
    public async Task<PaginatedResponse<T>> PaginateAsync<T>(
        IQueryable<T> query,
        PaginationParams paginationParams,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(paginationParams);

        if (paginationParams.PageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(paginationParams.PageNumber),
                "Page number must be greater than zero.");
        }

        if (paginationParams.PageSize < 1 ||
            paginationParams.PageSize > PaginationParams.MaxPageSize)
        {
            throw new ArgumentOutOfRangeException(
                nameof(paginationParams.PageSize),
                $"Page size must be between 1 and {PaginationParams.MaxPageSize}.");
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var skip = ((long)paginationParams.PageNumber - 1) * paginationParams.PageSize;
        var items = skip >= totalCount
            ? []
            : await query
                .Skip((int)skip)
                .Take(paginationParams.PageSize)
                .ToListAsync(cancellationToken);

        return new PaginatedResponse<T>
        {
            Items = items,
            PageNumber = paginationParams.PageNumber,
            PageSize = paginationParams.PageSize,
            TotalCount = totalCount
        };
    }
}
