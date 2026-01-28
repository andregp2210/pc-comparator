using MediatR;
using Microsoft.EntityFrameworkCore;
using PCComparator.Application.Interfaces;
using PCComparator.Application.Services;
using PCComparator.Domain.Exceptions;

namespace PCComparator.Application.Features.Equipment.Commands.DeleteEquipment;

public class DeleteEquipmentCommandHandler : IRequestHandler<DeleteEquipmentCommand, Unit>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    public DeleteEquipmentCommandHandler(IApplicationDbContext context, ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<Unit> Handle(DeleteEquipmentCommand request, CancellationToken cancellationToken)
    {
        var equipment = await _context.Equipment
            .Where(e => !e.IsDeleted)
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (equipment == null)
        {
            throw new NotFoundException($"Equipment with ID {request.Id} not found.");
        }

        equipment.SoftDelete();
        await _context.SaveChangesAsync(cancellationToken);

        // Invalidate cache after deleting equipment
        _cacheService.RemoveByPrefix("equipment:list:");
        _cacheService.Remove($"equipment:{request.Id}");

        return Unit.Value;
    }
}
