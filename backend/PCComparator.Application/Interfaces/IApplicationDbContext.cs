using Microsoft.EntityFrameworkCore;
using PCComparator.Domain.Entities;

namespace PCComparator.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Equipment> Equipment { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
