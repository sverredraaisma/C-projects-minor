using Microsoft.Extensions.Hosting;
using Nijntje.Core.Controllers;

namespace Nijntje.Core.Services;

internal class NijntjeHostedService(IBasicReceiver receiver, INijntjeRouter router) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await receiver.SetupQueueAsync(router.Topics);
        await receiver.StartReceivingAsync(router.Route);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await receiver.DisposeAsync();
    }
}