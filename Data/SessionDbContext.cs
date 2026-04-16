namespace eHONO.Data
{
    using eHONO.Models;
    using Microsoft.EntityFrameworkCore;

    public class SessionDbContext : DbContext
    {
        public SessionDbContext(DbContextOptions<SessionDbContext> options)
            : base(options)
        {
        }

        public DbSet<SessionParameter> SessionParameters { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SessionParameter>()
                .HasIndex(e => new { e.SessionId, e.ParameterKey })
                .IsUnique();
        }
    }
}
