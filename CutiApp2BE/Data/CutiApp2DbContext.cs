using CutiApp2.Enums;
using CutiApp2.Models;
using Microsoft.EntityFrameworkCore;

namespace CutiApp2.Data
{
    public class CutiApp2DbContext : DbContext
    {
        public CutiApp2DbContext(DbContextOptions<CutiApp2DbContext> options) : base(options)
        {

        }
        public DbSet<User> Users { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<LeaveBalance> LeaveBalances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // one-to-many
            modelBuilder.Entity<LeaveRequest>()
                .HasOne(lr => lr.User)
                .WithMany(u => u.LeaveRequests)
                .HasForeignKey(lr => lr.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // One-to-One
            modelBuilder.Entity<LeaveBalance>()
                .HasOne(lb => lb.User)
                .WithOne(u => u.LeaveBalance)
                .HasForeignKey<LeaveBalance>(lb => lb.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Default Value
            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.Status)
                .HasDefaultValue(EStatus.Pending);

            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();


            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasDefaultValue(ERole.Employee);

            modelBuilder.Entity<LeaveRequest>()
                .Property(lr => lr.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            modelBuilder.Entity<LeaveRequest>()
                .Property(u => u.Status)
                .HasDefaultValue(EStatus.Pending);
        }
    }
}
