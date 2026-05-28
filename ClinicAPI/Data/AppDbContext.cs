using ClinicAPI.Models;

using Microsoft.EntityFrameworkCore;
using static ClinicAPI.Models.Appointement;
using Appointement = ClinicAPI.Models.Appointement;

namespace ClinicAPI.Data
{


   
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Availability> Availabilities { get; set; }
        public DbSet<Appointement> Appointements { get; set; }
       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ── Users ──────────────────────────────────────────
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.FullName).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.Role).IsRequired().HasMaxLength(20);
            });

            // ── Availabilities ─────────────────────────────────
            modelBuilder.Entity<Availability>(entity =>
            {
                entity.HasKey(a => a.Id);

                entity.HasOne(a => a.Doctor)
                      .WithMany(u => u.Availabilities)
                      .HasForeignKey(a => a.DoctorId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Appointments ───────────────────────────────────
            modelBuilder.Entity<Appointement>(entity =>
            {
                entity.HasKey(a => a.Id);

                entity.HasOne(a => a.Doctor)
                      .WithMany(u => u.AppointementsAsDoctor)
                      .HasForeignKey(a => a.DoctorId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Patient)
                      .WithMany(u => u.AppointementsAsPatient)
                      .HasForeignKey(a => a.PatientId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Availability)
                      .WithMany(av => av.Appointements)
                      .HasForeignKey(a => a.AvailabilityId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(a => a.Status)
                      .HasDefaultValue("Pending");
            });

            
        }
    }
}