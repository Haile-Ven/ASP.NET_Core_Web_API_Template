using ASP.NET_Core_Web_API.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Core_Web_API.Data
{
    public class AppDbContext : IdentityDbContext<Account, Role, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<APIEndpoint> APIEndpoint { get; set; }
        public DbSet<EndPointRoleMapping> EndPointRoleMapping { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<APIEndpoint>(entity =>
            {
                entity.HasKey(e => e.APIEndpointID);
                entity.Property(e => e.APIName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.HttpMethod).IsRequired().HasMaxLength(10);
                entity.Property(e => e.Path).IsRequired().HasMaxLength(255);
                entity.Property(e => e.APIDescription).IsRequired().HasMaxLength(500);
            });


            modelBuilder.Entity<EndPointRoleMapping>(entity =>
            {
                entity.HasKey(e => new { e.RoleID, e.EndPointID });
                entity.Property(e => e.RoleID).IsRequired();
                entity.Property(e => e.EndPointID).IsRequired();

                entity.HasOne(e => e.Role)
                    .WithMany()
                    .HasForeignKey(e => e.RoleID)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.APIEndpoint)
                    .WithMany()
                    .HasForeignKey(e => e.EndPointID)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
