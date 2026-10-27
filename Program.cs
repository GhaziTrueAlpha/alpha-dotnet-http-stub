using StubDeck;

return await RunAsync(args);

static async Task<int> RunAsync(string[] args)
{
    if (args.Length > 0 && args[0] == "--self-test")
    {
        try
        {
            return await SelfTest.RunAsync() ? 0 : 1;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("self-test failed: " + ex.Message);
            return 1;
        }
    }
    if (args.Length == 0 || args[0] is "-h" or "--help")
    {
        Console.WriteLine("usage: stubdeck <routes.json> [--port 5055] [--latency MS] [--quiet]");
        Console.WriteLine("       stubdeck --self-test");
        Console.WriteLine("       GET/DELETE /__requests shows or clears the hit log");
        return args.Length == 0 ? 2 : 0;
    }
    string routesPath = "";
    int port = 5055;
    int latency = 0;
    bool quiet = false;
    for (int i = 0; i < args.Length; i++)
    {
        switch (args[i])
        {
            case "--port":
                if (i + 1 >= args.Length || !int.TryParse(args[++i], out port) || port < 0 || port > 65535)
                {
                    Console.Error.WriteLine("--port needs a value between 0 and 65535");
                    return 2;
                }
                break;
            case "--latency":
                if (i + 1 >= args.Length || !int.TryParse(args[++i], out latency) || latency < 0)
                {
                    Console.Error.WriteLine("--latency needs a non-negative millisecond value");
                    return 2;
                }
                break;
            case "--quiet":
                quiet = true;
                break;
            default:
                if (args[i].StartsWith('-'))
                {
                    Console.Error.WriteLine("unknown option: " + args[i]);
                    return 2;
                }
                if (routesPath.Length > 0)
                {
                    Console.Error.WriteLine("unexpected argument: " + args[i]);
                    return 2;
                }
                routesPath = args[i];
                break;
        }
    }
    if (routesPath.Length == 0)
    {
        Console.Error.WriteLine("missing routes file");
        return 2;
    }
    StubTable table;
    try
    {
        table = StubTable.Load(routesPath);
    }
    catch (Exception ex) when (ex is IOException or InvalidDataException or System.Text.Json.JsonException)
    {
        Console.Error.WriteLine("route file error: " + ex.Message);
        return 2;
    }
    using var server = new StubServer(table, latency, quiet);
    server.Start(port);
    Console.WriteLine($"stubdeck listening on http://localhost:{server.Port}/ ({table.Routes.Count} routes)");
    Console.WriteLine($"hit log: http://localhost:{server.Port}/__requests  (Ctrl+C to stop)");
    using var cts = new CancellationTokenSource();
    Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
    try { await server.ServeLoopAsync(cts.Token); } catch (OperationCanceledException) { }
    return 0;
}
