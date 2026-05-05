using Microsoft.EntityFrameworkCore;
using KMC_EventAPI.Models; // Models folder eke thiyena Event, Participant saha User classes ganna

namespace KMC_EventAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor eka: Meken thamai connection string eka Program.cs eken meyata labenne
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Database eke hadenna ona table tika methana danna ona
        public DbSet<Event> Events { get; set; }
        public DbSet<Participant> Participants { get; set; }

        // Private Panel eke admin/staff details thiyaganna aluth table eka
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Database eke table names wenas karanna ona nam methana danna puluwan
            modelBuilder.Entity<Event>().ToTable("Events");
            modelBuilder.Entity<Participant>().ToTable("Participants");

            // User table ekath map karamu
            modelBuilder.Entity<User>().ToTable("Users");
        }
    }
}