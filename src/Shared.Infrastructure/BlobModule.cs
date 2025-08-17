using Autofac;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Options;
using Shared.Infrastructure.Options;

namespace Shared.Infrastructure;

internal class BlobModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.Register(sp =>
        {
            var options = sp.Resolve<IOptions<BlobOptions>>();
            var connectionString = $"DefaultEndpointsProtocol=https;AccountName={options.Value.AccountName};" +
                                   $"AccountKey={options.Value.ApiKey};" +
                                   "EndpointSuffix=core.windows.net";
            return new BlobServiceClient(connectionString);
        });

        builder.Register(sp =>
        {
            var client = sp.Resolve<BlobServiceClient>();
            var options = sp.Resolve<IOptions<BlobOptions>>();
            return client.GetBlobContainerClient(options.Value.ContainerName);
        });
    }
}
