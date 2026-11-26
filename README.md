# .NET Regex Lab

Test the real `System.Text.RegularExpressions` engine in the browser:
[regex.swimburger.net](https://regex.swimburger.net/)

The lab runs entirely in Blazor WebAssembly. It highlights matches, exposes the
full `Match` → `Group` → `Capture` hierarchy, previews .NET replacements, and
generates ready-to-use runtime and `[GeneratedRegex]` C#.

## Features

- Real .NET 11 regex behavior—not a JavaScript approximation
- Core `RegexOptions`, configurable match timeout, and input safety limits
- Every capture from repeated groups
- Match highlighting and replacement preview
- Curated .NET-specific examples, including balancing groups and
  `NonBacktracking`
- Insertable pattern and replacement quick reference
- Generated C# using `Regex` and `[GeneratedRegex]`
- Local-only processing; patterns and test input are not transmitted

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)
- [Node.js 24](https://nodejs.org/)
- [pnpm 12](https://pnpm.io/installation)

## Run locally

```bash
dotnet run
```

## Build and test

```bash
pnpm install --frozen-lockfile
dotnet test tests/DotNetRegexLab.Tests/DotNetRegexLab.Tests.csproj
pnpm run build:cloudflare
pnpm exec playwright install chromium
pnpm run test:e2e
```

The Cloudflare build publishes the Blazor app to `dist/wwwroot` and serves it
through Workers Static Assets with SPA fallback routing. Compression is handled
by Cloudflare's network.

## Deploy

Confirm the `cf` CLI is authenticated to the intended Cloudflare account, then
run:

```bash
pnpm run deploy
```

The production Worker is configured for `regex.swimburger.net` with Workers
Logs and distributed tracing enabled.

## License

[MIT](LICENSE)
