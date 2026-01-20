using CqrsApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CqrsApi.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Product> Products { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
