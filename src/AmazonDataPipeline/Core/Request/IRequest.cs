using System.Net.Http;

namespace AmazonDataPipeline.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
