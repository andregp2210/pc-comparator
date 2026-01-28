using MediatR;
using PCComparator.Application.DTOs.Responses;

namespace PCComparator.Application.Features.Comparison.Commands.CompareEquipment;

public record CompareEquipmentCommand(
    int Equipment1Id,
    int Equipment2Id
) : IRequest<ComparisonResponse>;
