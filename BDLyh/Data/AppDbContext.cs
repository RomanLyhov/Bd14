using BDLyh.Models;

using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDLyh.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<UserProfile> UsersProf { get; set; }
        public DbSet<Role> Role { get; set; }
        public DbSet<InterestGroup> InterestGroups { get; set; } 
        public DbSet<UserInterestGroup> UserInterestGroups { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-HSO8LHG\\SQLEXPRESS; Database=DBLyhow; Trusted_Connection=true; TrustServerCertificate=true;",
                options => options.EnableRetryOnFailure());

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .HasOne(u => u.User)
                .WithOne(ps => ps.Student)
                .HasForeignKey<UserProfile>(ps => ps.StudentId);

            modelBuilder.Entity<Role>()
                .HasMany(r => r.Students)
                .WithOne(s => s.Role)
                .HasForeignKey(f => f.RoleId);

            modelBuilder.Entity<UserInterestGroup>()
               .HasKey(uig => new { uig.UserId, uig.InterestGroupId });

            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(ug => ug.User)
                .WithMany(gi => gi.UserInterestGroups)
                .HasForeignKey(gg => gg.UserId);

            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(g => g.InterestGroup)
                .WithMany(i => i.UserInterestGroups)
                .HasForeignKey(u => u.InterestGroupId);
        }
    }
}
