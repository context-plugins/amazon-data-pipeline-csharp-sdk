using AmazonDataPipeline.Core;
using AmazonDataPipeline.Core.Authentication;
using AmazonDataPipeline.Core.Authentication.ApiKey;

namespace AmazonDataPipeline;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonDataPipelineClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_DATA_PIPELINE_SIGV4"));
    }
}
