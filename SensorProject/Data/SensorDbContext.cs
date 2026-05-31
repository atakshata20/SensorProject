using Microsoft.EntityFrameworkCore;
using SensorProject.Models;

namespace SensorProject.Data;
public class SensorDbContext : DbContext
    {
        public SensorDbContext(
        DbContextOptions<SensorDbContext> options)
        : base(options)
        {
        }
        public DbSet<Device> Devices => Set<Device>();

        public DbSet<SensorReading> SensorReadings => Set<SensorReading>();

        public DbSet<Alert> Alerts => Set<Alert>();
    }

