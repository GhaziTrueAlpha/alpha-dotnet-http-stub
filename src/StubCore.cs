using System.Text.Json;

namespace StubDeck;

public sealed class StubRoute
{
    public string Method { get; set; } = "GET";
    public string Path { get; set; } = "/";
    public int Status { get; set; } = 200;
    public Dictionary<string, string> Headers { get; set; } = new();
    public string Body { get; set; } = "";
    public int DelayMs { get; set; } = 0;
}

public sealed class StubTable
{
    public List<StubRoute> Routes { get; set; } = new();

    public static StubTable Load(string path)
    {
        var opts = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };
        var table = JsonSerializer.Deserialize<StubTable>(File.ReadAllText(path), opts)
            ?? throw new InvalidDataException("route file is empty");
        table.Routes ??= new List<StubRoute>();
        foreach (var r in table.Routes)
        {
            if (string.IsNullOrWhiteSpace(r.Path) || !r.Path.StartsWith('/'))
                throw new InvalidDataException("route path must start with /: " + r.Path);
            if (r.Status < 100 || r.Status > 599)
                throw new InvalidDataException("invalid status code " + r.Status + " for " + r.Path);
            r.Method = string.IsNullOrWhiteSpace(r.Method) ? "GET" : r.Method.ToUpperInvariant();
            if (r.Body is null) r.Body = "";
            if (r.Headers is null) r.Headers = new Dictionary<string, string>();
        }
        return table;
    }
}
