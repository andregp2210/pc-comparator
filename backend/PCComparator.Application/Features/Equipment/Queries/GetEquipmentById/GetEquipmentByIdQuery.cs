using MediatR;
using PCComparator.Application.DTOs.Responses;

namespace PCComparator.Application.Features.Equipment.Queries.GetEquipmentById;

public record GetEquipmentByIdQuery(int Id) : IRequest<EquipmentResponse>;
