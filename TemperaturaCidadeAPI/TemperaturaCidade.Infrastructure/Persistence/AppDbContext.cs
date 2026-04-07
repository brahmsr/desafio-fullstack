using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TemperaturaCidade.Domain.Entities;
using TemperaturaCidade.Domain.Enums;

namespace TemperaturaCidade.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public DbSet<WeatherReading> WeatherReadings => Set<WeatherReading>();
        public DbSet<User> Users => Set<User>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Email).IsRequired().HasMaxLength(255);
                entity.Property(x => x.PasswordHash).IsRequired();
                entity.Property(x => x.CreatedAt).IsRequired();
                entity.HasIndex(x => x.Email).IsUnique();
            });

            modelBuilder.Entity<WeatherReading>(entity =>
            {
                entity.ToTable("weather_readings");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.City)
                    .HasMaxLength(255);

                entity.Property(x => x.Temperature)
                    .IsRequired();

                entity.Property(x => x.Unit)
                    .IsRequired()
                    .HasDefaultValue(TemperatureUnit.Celsius);

                entity.Property(x => x.RecordedAt)
                    .IsRequired();

                entity.Property(x => x.UserId)
                    .IsRequired(false);

                entity.HasOne<User>()
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(x => new { x.City, x.RecordedAt });
                entity.HasIndex(x => new { x.Latitude, x.Longitude, x.RecordedAt });
            });
        }
    }
}
