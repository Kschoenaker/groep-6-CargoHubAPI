using System.ComponentModel.DataAnnotations;

namespace MyApi.DTOs.Common.Pagination;

public class PaginationParams
{
    public const int MaxPageSize = 100;

    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, MaxPageSize)]
    public int PageSize { get; set; } = 10;
}
