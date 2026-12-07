using MyApi.DTOs.Common.Pagination;

namespace MyApi.Services.Common.Pagination;

public interface IPaginationService
{
    Task<PaginatedResponse<T>> PaginateAsync<T>(
        IQueryable<T> query,
        PaginationParams paginationParams,
        CancellationToken cancellationToken = default);
}
