using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Entities.Identity;

namespace TaskFlow.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        public DbSet<Project> Projects { get; }
        public DbSet<ProjectTask> ProjectTasks { get; } 
        public DbSet<RefreshToken> RefreshToken { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
