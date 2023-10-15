# StubDeck

> Client teams waste hours mocking half a backend just to test error states and latency. StubDeck is a local HTTP stub server that serves canned responses from a JSON route file, simulates per-route delays, and records every hit behind an inspectable /__requests endpoint.

**Stack:** C# (.NET)

**Status:** v0.14.0 development checkpoint (2023-10-15)

## Recent checkpoints
- v0.9.0 (2022-03-29): tighten add global latency simulation and per-route delay sleeps implementation notes in DEVLOG
- v0.10.0 (2022-05-27): add global latency simulation and per-route delay sleeps
- v0.11.0 (2022-06-05): refine expose /__requests hit log with reset endpoint implementation notes in DEVLOG
- v0.12.0 (2022-11-07): expose /__requests hit log with reset endpoint
- v0.13.0 (2023-10-05): add sample route fixture with verbs, delays and wildcard prefixes
- v0.14.0 (2023-10-15): summarize add built-in self-test harness against loopback server implementation notes in DEVLOG

## Next milestone
- v0.15.0: add built-in self-test harness against loopback server
