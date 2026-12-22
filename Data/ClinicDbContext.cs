using ClinicMangement.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ClinicMangement.Data
{
    public class ClinicDbContext : DbContext
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options) : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Clinic> Clinics { get; set; }

    }
}
