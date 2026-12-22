using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Text.Json;

namespace StubDeck;

public static class SelfTest
{
    public static async Task<bool> RunAsync()
    {
        int checks = 0;
        void Check(bool cond, string label)
        {
            checks++;
            if (!cond) throw new Exception("check failed: " + label);
        }
        var table = new StubTable
        {
            Routes = new List<StubRoute>
            {
                new() { Method = "GET", Path = "/api/items/*", Status = 200, Body = "wild" },
                new() { Method = "GET", Path = "/api/items/7", Status = 200, Headers = new() { ["X-Kind"] = "item" }, Body = "{\"id\":7}" },
                new() { Method = "POST", Path = "/api/items", Status = 201, DelayMs = 40, Body = "{\"created\":true}" },
                new() { Method = "*", Path = "/api/ping", Status = 204, Body = "" },
            }
        };
        using var server = new StubServer(table, latencyMs: 0, quiet: true);
        server.Start(0);
        using var cts = new CancellationTokenSource();
        var loop = server.ServeLoopAsync(cts.Token);
        using var http = new HttpClient { BaseAddress = new Uri($"http://localhost:{server.Port}") };
        try
        {
            var exact = await http.GetAsync("/api/items/7?verbose=1");
            Check(exact.StatusCode == HttpStatusCode.OK, "exact status");
            Check((await exact.Content.ReadAsStringAsync()) == "{\"id\":7}", "exact body beats wildcard");
            Check(exact.Headers.TryGetValues("X-Kind", out var kind) && kind.First() == "item", "custom header");

            var wild = await http.GetAsync("/api/items/999");
            Check(wild.StatusCode == HttpStatusCode.OK && (await wild.Content.ReadAsStringAsync()) == "wild", "wildcard body");

            var trailing = await http.GetAsync("/api/items/7/");
            Check(trailing.StatusCode == HttpStatusCode.OK, "trailing slash normalized");

            var gone = await http.DeleteAsync("/api/items/7");
            Check(gone.StatusCode == HttpStatusCode.NotFound, "unmatched method returns 404");

            var ping = await http.DeleteAsync("/api/ping");
            Check(ping.StatusCode == HttpStatusCode.NoContent, "any-method route");

            var watch = Stopwatch.StartNew();
            var created = await http.PostAsync("/api/items", new StringContent("{\"name\":\"pad\"}"));
            watch.Stop();
            Check(created.StatusCode == HttpStatusCode.Created, "post status");
            Check(watch.ElapsedMilliseconds >= 35, "per-route delay honored");

            var logText = await http.GetStringAsync("/__requests");
            using var doc = JsonDocument.Parse(logText);
            Check(doc.RootElement.GetArrayLength() == 6, "six hits recorded");
            Check(logText.Contains("\"status\":201") && logText.Contains("\"delayMs\":40"), "hit log captures status and delay");
            Check(logText.Contains("\"bodyBytes\":14"), "request body size captured");

            var reset = await http.DeleteAsync("/__requests");
            Check(reset.StatusCode == HttpStatusCode.NoContent, "reset returns 204");
            Check((await http.GetStringAsync("/__requests")) == "[]", "reset clears hit log");
        }
        finally
        {
            cts.Cancel();
            try { await loop; } catch { }
        }
        Console.WriteLine($"self-test passed: {checks} checks");
        return true;
    }
}
