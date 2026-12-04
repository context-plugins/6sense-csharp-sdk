using System;
using System.Collections.Generic;
using Sense6.Core.Authentication;
using Sense6.Core.Configuration;
using Sense6.Core.Hooks;
using Sense6.Servers;

namespace Sense6;

public class Sense6ClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = new();
    public LoggingOptions Logging { get; set; } = new();
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
    public ServerOptions Server { get; set; } = new();
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(100);
    /// <summary>
    /// Maximum time to wait for the next frame of a streaming (SSE) response before the stream is
    /// torn down with a timeout. Bounds only the wait for the server between frames, never the
    /// caller's own processing time. Set to <c>System.Threading.Timeout.InfiniteTimeSpan</c> to wait
    /// indefinitely.
    /// </summary>
    public TimeSpan StreamReadTimeout { get; set; } = TimeSpan.FromSeconds(60);
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    /// <summary>
    /// Token-based auth. Format: <c>Token &lt;api_token&gt;</c>.
    /// </summary>
    public string? TokenAuth { get; set; }
    public CredentialProvider<string>? TokenAuthProvider { get; set; }
    public string? ApiKey { get; set; }
    public CredentialProvider<string>? ApiKeyProvider { get; set; }
}
