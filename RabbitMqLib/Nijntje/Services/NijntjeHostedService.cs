using Microsoft.Extensions.Hosting;
using Nijntje.Config;

namespace Nijntje.Services;

public class NijntjeHostedService(IBasicReceiver basicReceiver, INijntjeRouter nijntjeRouter) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await basicReceiver.SetupQueueAsync(nijntjeRouter.Topics);
        await basicReceiver.StartReceivingAsync(nijntjeRouter.Route);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    { 
        basicReceiver.Dispose();
        return Task.CompletedTask;
    }
}