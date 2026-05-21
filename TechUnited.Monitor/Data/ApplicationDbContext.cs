using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TechUnited.Monitor.Models; // We will create this next

namespace TechUnited.Monitor.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // 1. Current Status Table (Zabbix-style Inventory)
    public DbSet<Device> Devices { get; set; }

    // 2. Historical Logs Table (For AI analysis/Trends)
    public DbSet<DeviceLog> DeviceLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Optimize the database for searching by Hostname and Timestamp
        builder.Entity<Device>().HasKey(d => d.Hostname);
        builder.Entity<DeviceLog>().HasIndex(d => d.Timestamp);
    }
}