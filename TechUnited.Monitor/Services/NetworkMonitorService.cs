using System.Net.NetworkInformation;
using TechUnited.Monitor.Data;
using TechUnited.Monitor.Models;

namespace TechUnited.Monitor.Services;

public class NetworkMonitorService
{
    private readonly IServiceProvider _serviceProvider;

    public NetworkMonitorService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<List<DeviceLog>> CheckDomainControllers()
    {
        var devices = new List<(string Name, string IP)>
        {
            ("TUPDC25", "10.0.0.18"),
            ("CORETUDC", "10.0.0.88")
        };

        var results = new List<DeviceLog>();
        using var scope = _serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        foreach (var dev in devices)
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(dev.IP, 1000);

            var log = new DeviceLog
            {
                DeviceName = dev.Name,
                IPAddress = dev.IP,
                IsOnline = reply.Status == IPStatus.Success,
                Latency = reply.RoundtripTime
            };

            results.Add(log);
            db.DeviceLogs.Add(log);
        }

        await db.SaveChangesAsync();
        return results;
    }
}