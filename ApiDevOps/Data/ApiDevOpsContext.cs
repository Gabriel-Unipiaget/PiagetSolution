using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Domain.Models;

namespace ApiDevOps.Data
{
    public class ApiDevOpsContext : DbContext
    {
        public ApiDevOpsContext (DbContextOptions<ApiDevOpsContext> options)
            : base(options)
        {
        }

        public DbSet<Domain.Models.Aluno> Aluno { get; set; } = default!;
    }
}
