using MediatR;

namespace PCComparator.Application.Features.Equipment.Commands.DeleteEquipment;

public record DeleteEquipmentCommand(int Id) : IRequest<Unit>;
