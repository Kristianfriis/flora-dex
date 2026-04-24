using System;
using FloraDex.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FloraDex.Web.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<Plant> Plants { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
