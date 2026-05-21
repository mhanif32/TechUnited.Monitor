public class DeviceLog
{
    public int Id { get; set; }
    public string DeviceName { get; set; } = "";
    public string IPAddress { get; set; } = "";
    public bool IsOnline { get; set; }
    public long Latency { get; set; }
    // --- ADD THESE FIELDS ---
    public double CpuUsage { get; set; }
    public double MemoryUsage { get; set; }
    // ------------------------
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}