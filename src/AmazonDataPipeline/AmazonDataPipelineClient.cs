using System.Net.Http;
using AmazonDataPipeline.Api;
using AmazonDataPipeline.Core;
using AmazonDataPipeline.Core.Configuration;
using AmazonDataPipeline.Core.Logging;
using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Data Pipeline. 9 operation(s).
/// </summary>
public sealed class AmazonDataPipelineClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonDataPipelineClient(HttpClient httpClient, AmazonDataPipelineClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonDataPipelineClient/2012-10-29 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2012-10-29"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_DATA_PIPELINE_LOG"),
            "AmazonDataPipelineClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public PipelineObjects PipelineObjects => field ??= new PipelineObjects(_rawClient, _server, _auth);

    public PipelineRuns PipelineRuns => field ??= new PipelineRuns(_rawClient, _server, _auth);

    public Pipelines Pipelines => field ??= new Pipelines(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);
}
