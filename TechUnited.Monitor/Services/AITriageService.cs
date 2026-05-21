using Microsoft.Extensions.AI;
using TechUnited.Monitor.Data;

namespace TechUnited.Monitor.Services;

public class AITriageService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly IChatClient _ai;

    public AITriageService(IServiceProvider services, IChatClient ai)
    {
        _services = services;
        _ai = ai;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // AI Logic will go here later
            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}