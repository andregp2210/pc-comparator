using MediatR;
using PCComparator.Application.DTOs.Responses;
using PCComparator.Domain.Enums;

namespace PCComparator.Application.Features.Equipment.Queries.GetEquipments;

public record GetEquipmentsQuery(
    decimal? MinRAM = null,
    decimal? MaxRAM = null,
    StorageType? StorageType = null,
    decimal? MinWeight = null,
    decimal? MaxWeight = null,
    string? SortBy = null,
    string? SortOrder = null,
    int Page = 1,
    int PageSize = 20
) : IRequest<PagedResponse<EquipmentResponse>>;
