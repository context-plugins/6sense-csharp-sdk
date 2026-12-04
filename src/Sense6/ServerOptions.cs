using Sense6.Servers;

namespace Sense6;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public Default6SenseEnrichmentApiOptions Default6SenseEnrichmentApi { get; set; } = new();
    public DefaultScribeScoringApiOptions DefaultScribeScoringApi { get; set; } = new();
}
