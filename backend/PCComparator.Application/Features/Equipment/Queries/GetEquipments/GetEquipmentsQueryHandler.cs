using MediatR;
using Microsoft.EntityFrameworkCore;
using PCComparator.Application.DTOs.Responses;
using PCComparator.Application.Interfaces;
using PCComparator.Application.Services;

namespace PCComparator.Application.Features.Equipment.Queries.GetEquipments;

public class GetEquipmentsQueryHandler : IRequestHandler<GetEquipmentsQuery, PagedResponse<EquipmentResponse>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    public GetEquipmentsQueryHandler(IApplicationDbContext context, ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<PagedResponse<EquipmentResponse>> Handle(GetEquipmentsQuery request, CancellationToken cancellationToken)
    {
        // Generate cache key from query parameters
        var cacheKey = $"equipment:list:{request.Page}:{request.PageSize}:{request.MinRAM}:{request.MaxRAM}:{request.StorageType}:{request.MinWeight}:{request.MaxWeight}:{request.SortBy}:{request.SortOrder}";

        return await _cacheService.GetOrCreateAsync(
            cacheKey,
            async () => await ExecuteQuery(request, cancellationToken),
            TimeSpan.FromMinutes(1)
        ) ?? PagedResponse<EquipmentResponse>.CreateSuccess(new List<EquipmentResponse>(), 1, 20, 0);
    }

    private async Task<PagedResponse<EquipmentResponse>> ExecuteQuery(GetEquipmentsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Equipment
            .AsNoTracking()
            .Where(e => !e.IsDeleted)
            .AsQueryable();

        // Apply filters
        if (request.MinRAM.HasValue)
        {
            query = query.Where(e => e.RAMValue >= request.MinRAM.Value);
        }

        if (request.MaxRAM.HasValue)
        {
            query = query.Where(e => e.RAMValue <= request.MaxRAM.Value);
        }

        if (request.StorageType.HasValue)
        {
            query = query.Where(e => e.StorageType == request.StorageType.Value);
        }

        if (request.MinWeight.HasValue)
        {
            query = query.Where(e => e.WeightValue >= request.MinWeight.Value);
        }

        if (request.MaxWeight.HasValue)
        {
            query = query.Where(e => e.WeightValue <= request.MaxWeight.Value);
        }

        // Apply sorting
        var sortBy = request.SortBy?.ToLower() ?? "createdAt";
        var sortOrder = request.SortOrder?.ToLower() ?? "desc";

        query = sortBy switch
        {
            "ramvalue" => sortOrder == "asc"
                ? query.OrderBy(EquipmentExpressions.RAMInGB())
                : query.OrderByDescending(EquipmentExpressions.RAMInGB()),
            "storagevalue" => sortOrder == "asc"
                ? query.OrderBy(EquipmentExpressions.StorageInGB())
                : query.OrderByDescending(EquipmentExpressions.StorageInGB()),
            "weightvalue" => sortOrder == "asc"
                ? query.OrderBy(EquipmentExpressions.WeightInKg())
                : query.OrderByDescending(EquipmentExpressions.WeightInKg()),
            "performancescore" => sortOrder == "asc"
                ? query.OrderBy(e => e.PerformanceScore)
                : query.OrderByDescending(e => e.PerformanceScore),
            "createdat" => sortOrder == "asc"
                ? query.OrderBy(e => e.CreatedAt)
                : query.OrderByDescending(e => e.CreatedAt),
            _ => query.OrderByDescending(e => e.CreatedAt)
        };

        // Get total count before pagination
        var totalItems = await query.CountAsync(cancellationToken);

        // Apply pagination
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var page = Math.Max(request.Page, 1);
        var skip = (page - 1) * pageSize;

        var sql = query.ToQueryString();

        var equipment = await query
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var data = equipment.Select(e => new EquipmentResponse(
            Id: e.Id,
            RAMValue: e.RAMValue,
            RAMUnit: e.RAMUnit.ToString(),
            StorageValue: e.StorageValue,
            StorageUnit: e.StorageUnit.ToString(),
            StorageType: e.StorageType.ToString(),
            USB2Count: e.USB2Count,
            USB3Count: e.USB3Count,
            USBCCount: e.USBCCount,
            WeightValue: e.WeightValue,
            WeightUnit: e.WeightUnit.ToString(),
            PSUWatts: e.PSUWatts,
            ProcessorName: e.ProcessorName,
            GraphicsCardName: e.GraphicsCardName,
            RAMInGB: e.GetRAMInGB(),
            StorageInGB: e.GetStorageInGB(),
            WeightInKg: e.GetWeightInKg(),
            WeightDisplay: e.GetWeightDisplay(),
            PerformanceScore: e.PerformanceScore,
            CreatedAt: e.CreatedAt,
            UpdatedAt: e.UpdatedAt
        )).ToList();

        return PagedResponse<EquipmentResponse>.CreateSuccess(
            data: data,
            page: page,
            pageSize: pageSize,
            totalItems: totalItems
        );
    }
}
