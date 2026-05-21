using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechUnited.Monitor.Data;
using TechUnited.Monitor.Models;

namespace TechUnited.Monitor.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BeaconController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public BeaconController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> ReceiveBeacon([FromBody] BeaconRequest request)
    {
        // 1. Update/Add Device (Current Status)
        // ... your existing device update logic ...

        // 2. Create the Historical Log Entry
        var log = new DeviceLog
        {
            DeviceName = request.Hostname,
            IPAddress = Request.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0",
            IsOnline = true,
            CpuUsage = request.Cpu,   // Passing agent data to log
            MemoryUsage = request.Ram, // Passing agent data to log
            Timestamp = DateTime.UtcNow
        };

        _context.DeviceLogs.Add(log);
        await _context.SaveChangesAsync();
        return Ok();
    }
}

// Simple class to match what the Agent sends
// Update this in BeaconController.cs to match Agent's fields
public record BeaconRequest(string Hostname, string OS, double Cpu, double Ram);