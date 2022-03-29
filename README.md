# StubDeck

> Client teams waste hours mocking half a backend just to test error states and latency. StubDeck is a local HTTP stub server that serves canned responses from a JSON route file, simulates per-route delays, and records every hit behind an inspectable /__requests endpoint.

**Stack:** C# (.NET)

**Status:** v0.9.0 development checkpoint (2022-03-29)

## Recent checkpoints
- v0.4.0 (2020-01-19): add exact and wildcard route matching with query stripping
- v0.5.0 (2020-01-22): refine serve canned responses from HttpListener and record hits implementation notes in DEVLOG
- v0.6.0 (2020-01-29): review serve canned responses from HttpListener and record hits implementation notes in DEVLOG
- v0.7.0 (2021-07-18): serve canned responses from HttpListener and record hits
- v0.8.0 (2022-03-27): wire CLI argument parsing and graceful Ctrl+C shutdown
- v0.9.0 (2022-03-29): tighten add global latency simulation and per-route delay sleeps implementation notes in DEVLOG

## Next milestone
- v0.10.0: add global latency simulation and per-route delay sleeps
