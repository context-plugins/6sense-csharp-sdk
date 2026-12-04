using Sense6.Core.Models;

namespace Sense6.Servers;

public class DefaultScribeScoringApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(
            Production.BaseUrl,
            path,
            [new ServerVariable("defaultHost", Production.DefaultHost)]));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://{defaultHost}";
        public string DefaultHost { get; set; } = "www.example.com";
    }
}
