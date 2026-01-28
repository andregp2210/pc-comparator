using MediatR;
using Microsoft.EntityFrameworkCore;
using PCComparator.Application.DTOs.Responses;
using PCComparator.Application.Interfaces;
using PCComparator.Application.Services;
using PCComparator.Domain.Exceptions;

namespace PCComparator.Application.Features.Equipment.Queries.GetEquipmentById;

public class GetEquipmentByIdQueryHandler : IRequestHandler<GetEquipmentByIdQuery, EquipmentResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    public GetEquipmentByIdQueryHandler(IApplicationDbContext context, ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<EquipmentResponse> Handle(GetEquipmentByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"equipment:{request.Id}";

        var result = await _cacheService.GetOrCreateAsync(
            cacheKey,
            async () => await FetchEquipment(request.Id, cancellationToken),
            TimeSpan.FromMinutes(5)
        );

        return result ?? throw new NotFoundException($"Equipment with ID {request.Id} not found.");
    }

    private async Task<EquipmentResponse?> FetchEquipment(int id, CancellationToken cancellationToken)
    {
        var equipment = await _context.Equipment
            .AsNoTracking()
            .Where(e => !e.IsDeleted)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

        if (equipment == null)
        {
            return null;
        }

        return new EquipmentResponse(
            Id: equipment.Id,
            RAMValue: equipment.RAMValue,
            RAMUnit: equipment.RAMUnit.ToString(),
            StorageValue: equipment.StorageValue,
            StorageUnit: equipment.StorageUnit.ToString(),
            StorageType: equipment.StorageType.ToString(),
            USB2Count: equipment.USB2Count,
            USB3Count: equipment.USB3Count,
            USBCCount: equipment.USBCCount,
            WeightValue: equipment.WeightValue,
            WeightUnit: equipment.WeightUnit.ToString(),
            PSUWatts: equipment.PSUWatts,
            ProcessorName: equipment.ProcessorName,
            GraphicsCardName: equipment.GraphicsCardName,
            RAMInGB: equipment.GetRAMInGB(),
            StorageInGB: equipment.GetStorageInGB(),
            WeightInKg: equipment.GetWeightInKg(),
            WeightDisplay: equipment.GetWeightDisplay(),
            PerformanceScore: equipment.PerformanceScore,
            CreatedAt: equipment.CreatedAt,
            UpdatedAt: equipment.UpdatedAt
        );
    }
}
