using PCComparator.Domain.Enums;

namespace PCComparator.Application.DTOs.Requests;

public record EquipmentFilterRequest(
    decimal? MinRAM = null,
    decimal? MaxRAM = null,
    StorageType? StorageType = null,
    decimal? MinWeight = null,
    decimal? MaxWeight = null,
    string? SortBy = null,
    string? SortOrder = null,
    int Page = 1,
    int PageSize = 20
);
