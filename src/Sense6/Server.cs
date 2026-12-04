using Sense6.Core.Models;
using Sense6.Servers;

namespace Sense6;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate Default6SenseEnrichmentApi(string path) =>
        _options.Default6SenseEnrichmentApi.Resolve(_environment, path);
    internal UrlTemplate DefaultScribeScoringApi(string path) =>
        _options.DefaultScribeScoringApi.Resolve(_environment, path);
}
