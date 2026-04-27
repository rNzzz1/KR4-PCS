using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using TouristGuide.Models;

namespace TouristGuide.Data;

public class TouristGuideDbContext : DbContext
{
    public DbSet<City> Cities => Set<City>();
    public DbSet<Attraction> Attractions => Set<Attraction>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var dbDirectory = Path.Combine(appData, "TouristGuide");
        Directory.CreateDirectory(dbDirectory);
        optionsBuilder.UseSqlite($"Data Source={Path.Combine(dbDirectory, "tourist-guide.db")}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<City>(entity =>
        {
            entity.Property(city => city.Name).IsRequired();
            entity.Property(city => city.Region).IsRequired();
            entity.Property(city => city.ShortDescription).IsRequired();
            entity.Property(city => city.History).IsRequired();
            entity.Property(city => city.PhotoPath).IsRequired();
            entity.Property(city => city.CoatOfArmsPath).IsRequired();
        });

        modelBuilder.Entity<Attraction>(entity =>
        {
            entity.Property(attraction => attraction.Name).IsRequired();
            entity.Property(attraction => attraction.ShortDescription).IsRequired();
            entity.Property(attraction => attraction.History).IsRequired();
            entity.Property(attraction => attraction.PhotoPath).IsRequired();
            entity.Property(attraction => attraction.WorkingHours).IsRequired();
            entity.Property(attraction => attraction.TicketPrice).IsRequired();

            entity
                .HasOne(attraction => attraction.City)
                .WithMany(city => city.Attractions)
                .HasForeignKey(attraction => attraction.CityId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
