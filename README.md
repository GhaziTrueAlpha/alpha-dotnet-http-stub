# StubDeck

Client teams waste hours mocking half a backend just to test error states and latency. StubDeck is a local HTTP stub server that serves canned responses from a JSON route file, simulates per-route delays, and records every hit behind an inspectable /__requests endpoint.

**Stack:** C# (.NET)  
**Edition:** Public  
**Maintainer:** Alpha Insiders

## Features
- JSON route file with method, path, status, headers, body and per-route delayMs
- Exact routes win over trailing-star wildcard prefixes, with query strings and trailing slashes normalized
- Global --latency simulation plus GET and DELETE /__requests to inspect or clear the hit log
- Built-in --self-test that boots a loopback server and verifies matching, delays and logging

## Quick start
```bash
Run dotnet run -- routes.json --port 5055 --latency 25. Point a client at http://localhost:5055, then GET /__requests to see recorded hits or DELETE /__requests to clear them. Run dotnet run -- --self-test for the loopback assertions.
```

## Project layout
- `CHANGELOG.md`
- `LICENSE`
- `Program.cs`
- `README.md`
- `StubDeck.csproj`
- `VERSION`
- `docs/DEVLOG.md`
- `routes.json`
- `src/SelfTest.cs`
- `src/StubCore.cs`
- `src/StubServer.cs`

## Versioning
This repository follows a versioned commit timeline: each commit in the history records a concrete milestone, starting from 0.1.0 up to v1.0.0. See `CHANGELOG.md` for the full release timeline.

## License
MIT © 2026 Alpha Insiders
