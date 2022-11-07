using System.Net;
using System.Text;
using System.Text.Json;

namespace StubDeck;

public sealed record Hit(string Method, string Path, int Status, int DelayMs, DateTimeOffset At);

public sealed class StubServer : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    private readonly StubTable _table;
    private readonly int _latencyMs;
    private readonly bool _quiet;
    private readonly List<Hit> _hits = new();
    private HttpListener? _listener;

    public int Port { get; private set; }

    public StubServer(StubTable table, int latencyMs = 0, bool quiet = false)
    {
        _table = table;
        _latencyMs = Math.Max(0, latencyMs);
        _quiet = quiet;
    }

    public void Start(int port)
    {
        Port = port > 0 ? port : FindFreePort();
        _listener = new HttpListener();
        _listener.Prefixes.Add($"http://localhost:{Port}/");
        _listener.Start();
    }

    public void Dispose()
    {
        try { _listener?.Stop(); _listener?.Close(); } catch { }
        _listener = null;
    }

    private static int FindFreePort()
    {
        var probe = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        int p = ((IPEndPoint)probe.LocalEndpoint).Port;
        probe.Stop();
        return p;
    }

    public async Task ServeLoopAsync(CancellationToken ct)
    {
        if (_listener == null) throw new InvalidOperationException("call Start first");
        using var reg = ct.Register(() => { try { _listener?.Stop(); } catch { } });
        while (!ct.IsCancellationRequested)
        {
            HttpListenerContext ctx;
            try { ctx = await _listener.GetContextAsync(); }
            catch (Exception) { break; }
            _ = Task.Run(() => HandleAsync(ctx));
        }
    }

    private void Record(Hit hit)
    {
        _hits.Add(hit);
        if (!_quiet) Console.WriteLine($"{(int)hit.At.ToUnixTimeMilliseconds() % 100000,5}  {hit.Method,-6} {hit.Path} -> {hit.Status} ({hit.DelayMs}ms)");
    }

    private async Task HandleAsync(HttpListenerContext ctx)
    {
        var req = ctx.Request;
        var resp = ctx.Response;
        var method = req.HttpMethod.ToUpperInvariant();
        var path = req.Url?.AbsolutePath ?? "/";
        try
        {
            if (path == "/__requests" && method == "GET")
            {
                await WriteAsync(resp, 200, "application/json; charset=utf-8", JsonSerializer.Serialize(_hits.ToArray(), JsonOpts));
                return;
            }
            if (path == "/__requests" && method == "DELETE")
            {
                _hits.Clear();
                await WriteAsync(resp, 204, "application/json; charset=utf-8", "");
                return;
            }
            var route = _table.Match(method, path);
            if (route == null)
            {
                var err = "{\"error\":\"no stub route\",\"method\":\"" + method + "\",\"path\":\"" + path + "\"}";
                await WriteAsync(resp, 404, "application/json; charset=utf-8", err);
                Record(new Hit(method, path, 404, 0, DateTimeOffset.UtcNow));
                return;
            }
            int delay = _latencyMs + Math.Max(0, route.DelayMs);
            if (delay > 0) await Task.Delay(delay);
            string contentType = "application/json; charset=utf-8";
            foreach (var kv in route.Headers)
            {
                if (string.Equals(kv.Key, "Content-Type", StringComparison.OrdinalIgnoreCase)) contentType = kv.Value;
                else resp.Headers[kv.Key] = kv.Value;
            }
            await WriteAsync(resp, route.Status, contentType, route.Body);
            Record(new Hit(method, path, route.Status, delay, DateTimeOffset.UtcNow));
        }
        finally
        {
            try { resp.Close(); } catch { }
        }
    }

    private static async Task WriteAsync(HttpListenerResponse resp, int status, string contentType, string body)
    {
        resp.StatusCode = status;
        var bytes = Encoding.UTF8.GetBytes(body);
        if (status != 204)
        {
            resp.ContentType = contentType;
            resp.ContentLength64 = bytes.Length;
        }
        if (bytes.Length > 0) await resp.OutputStream.WriteAsync(bytes);
    }
}
