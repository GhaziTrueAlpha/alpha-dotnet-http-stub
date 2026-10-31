# StubDeck

> Client teams waste hours mocking half a backend just to test error states and latency. StubDeck is a local HTTP stub server that serves canned responses from a JSON route file, simulates per-route delays, and records every hit behind an inspectable /__requests endpoint.

**Stack:** C# (.NET)

**Status:** v0.18.0 development checkpoint (2026-10-31)

## Recent checkpoints
- v0.13.0 (2023-10-05): add sample route fixture with verbs, delays and wildcard prefixes
- v0.14.0 (2023-10-15): summarize add built-in self-test harness against loopback server implementation notes in DEVLOG
- v0.15.0 (2024-02-01): add built-in self-test harness against loopback server
- v0.16.0 (2026-09-19): prefer exact routes over wildcards and reject duplicate route keys
- v0.17.0 (2026-10-27): surface malformed route JSON as clean CLI errors
- v0.18.0 (2026-10-31): expand harden request logging with body drain and thread-safe snapshots implementation notes in DEVLOG

## Next milestone
- v0.19.0: harden request logging with body drain and thread-safe snapshots
