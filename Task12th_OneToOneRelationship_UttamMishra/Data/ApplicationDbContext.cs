using Microsoft.EntityFrameworkCore;
using Task12th_OneToOneRelationship_UttamMishra.Models;

namespace Task12th_OneToOneRelationship_UttamMishra.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Person> People { get; set; }
        public DbSet<Passport> Passports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure one-to-one relationship
            modelBuilder.Entity<Person>()
                .HasOne(p => p.Passport)
                .WithOne(pp => pp.Person)
                .HasForeignKey<Passport>(pp => pp.Personal);
        }

    }
}
