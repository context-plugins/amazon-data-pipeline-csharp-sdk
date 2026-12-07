using AmazonDataPipeline.Core.Models;

namespace AmazonDataPipeline.Servers;

public class DefaultOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(
            Production.BaseUrl,
            path,
            [new ServerVariable("region", Production.Region)]));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://datapipeline.{region}.amazonaws.com";
        public string Region { get; set; } = "us-east-1";
    }
}
