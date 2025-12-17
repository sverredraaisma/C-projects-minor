using Microsoft.Extensions.Hosting;
using Nijntje.Config;

namespace Nijntje.Services;

public class NijntjeHostedService(IBasicReceiver basicReceiver, INijntjeRouter nijntjeRouter) : IHostedService
{
    private readonly IBasicReceiver _receiver = basicReceiver;
    private readonly INijntjeRouter _router = nijntjeRouter;
    
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await _receiver.SetupQueueAsync(_router.Topics);
        await _receiver.StartReceivingAsync(_router.Route);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    { 
        _receiver.Dispose();
        return Task.CompletedTask;
    }
}