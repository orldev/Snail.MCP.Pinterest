# Snail.MCP.Pinterest

Lets an agent read, publish, analyse and tidy one Pinterest account's boards and pins through Pinterest API v5.

Its tools: [docs/reference/tools](docs/reference/tools/index.md), written from the server itself. Built on
[Snail.Sdk](https://github.com/orldev/Snail.Sdk): the rules, the dotnet tool package, publishing into `~/.s3l-mcp`, the
shared workflows.

Every tool answers with the envelope of `Snail.Sdk.Mcp.Hosting.Answers.ToolAnswer`, `{"ok":true,"data":…}` or
`{"ok":false,"error":…,"hint":…,"type":…}` flagged `isError`; a tool that throws is answered the same way
(`Snail.Sdk.Mcp.Hosting`'s `ExplainFailures`).

```bash
dotnet publish src -c Release -r osx-arm64 -p:SnailMcpInstall=true    # ~/.s3l-mcp/Snail.MCP.Pinterest/current
```

## Settings

The settings file of the server, then the variables, which win. The token is a secret: keep it in the settings file
rather than in a client's configuration.

| Variable | Default | Meaning |
| --- | --- | --- |
| `SNAIL_MCP_PINTEREST_TOKEN` | — | An access token of the account, generated for the app at developers.pinterest.com with `user_accounts:read`, `boards:read`, `pins:read`. Without one the server starts and `pinterest_diagnose` says what to set. |
| `SNAIL_MCP_PINTEREST_SANDBOX` | `false` | `true` sends every request to `api-sandbox.pinterest.com` instead of the account. |
| `SNAIL_MCP_PINTEREST_DAILY_BUDGET` | `1000` | The most requests a day this server sends. 1000 is a Trial app's limit for the whole app; `0` counts without a limit (Standard access). |

## The quota

A Trial app has 1000 requests a day for everything it does, and one careless burst can spend them, so every request is
counted before it is sent:

- the count lives in `~/.s3l-mcp-pinterest/requests.json`, shared by every session of the server, since a stdio
  server is a process per session and a count in memory would start from zero in each;
- the day is the UTC day;
- a request past the budget is never sent (`quotaSpent`);
- a 429 from Pinterest stops every request until the time it named in `Retry-After`, or for a minute (`rateLimited`).

`pinterest_diagnose` shows the count without spending it, and spends one request only to say whose the token is.

## Roadmap

| Stage | What | Access |
| --- | --- | --- |
| 0 | The server, settings, the client of API v5 with the quota guard, `pinterest_diagnose` | — |
| 1 | `pinterest_login`: OAuth with a loopback redirect, the refresh token kept in the settings folder (`chmod 600`) and the access token renewed by itself; reading the account, boards, sections and pins, `pinterest_view_pin` with the picture; `pinterest_sync` into a local mirror (SQLite and thumbnails from the CDN, which spends no API quota) | Trial |
| 2 | Analysis on the mirror: picture vectors from the Imagery server, clusters by look, contact sheets an Ollama vision model names; near-duplicates by vector; outbound links that no longer answer (a HEAD request each, no API quota); analytics of the account and its pins | Trial |
| 3 | Writing; `pinterest_plan` and `pinterest_apply` for tidying, with the safeguards below | Trial (sandbox), then Standard |
| 4 | Keyword trends; inspiration as search of the mirror by words (the text side of the same vectors); video pins | Standard |

OAuth comes first because a test token generated in the app's page lives 24 hours: the server cannot rely on one.

On Trial access, pins and boards the app creates are sandbox entities only their creator sees, so moving the real
account's pins waits for Standard access, which Pinterest grants after a review with a video of the OAuth flow.

### Safeguards of tidying

- **A journal and undo.** Pinterest has no bin: `pinterest_apply` writes every move before it makes it, so a plan can
  be taken back move by move. A pin is never deleted in bulk; a deletion is named one by one and confirmed.
- **What is not the account's own is left alone.** Group boards hold pins of their collaborators; secret and archived
  boards are shown in a plan and moved only when the plan says so by name.
- **A slow hand.** Hundreds of moves a minute read as spam even with Standard access, so writes go at a measured pace
  and a plan states how long it will take.
- **Through the API only.** No browser automation around Pinterest's limits: it breaks its terms.
- **If Standard is refused**, reading, analysis and plans still work; the plan is then a list a person carries out.
