# IndiaFinMcp

An MCP (Model Context Protocol) server in C# that gives AI assistants like Claude accurate Indian personal-finance calculators.

LLMs are good at explaining money but bad at arithmetic. IndiaFinMcp does the math in code, so answers about SIPs, loans and tax are exact, in rupees, with Indian number formatting (₹12,54,000).

## Tools

| Tool | What it does | Status |
| --- | --- | --- |
| `CalculateSip` | Future value of a monthly SIP, total invested and gain | ✅ Done |
| `CalculateEmi` | Monthly EMI, total interest and total payment for a loan | 🚧 Next |
| `CompareTaxRegimes` | Old vs new income tax regime for a given salary | 📝 Planned |

### Example

> "If I invest ₹10,450 a month at 12% for 10 years, how much will I have?"

```
Invested: ₹12,54,000
Future value: ₹24,27,943
Gain: ₹11,73,943
```

## Tech stack

- .NET 10, C#
- [ModelContextProtocol](https://www.nuget.org/packages/ModelContextProtocol) (official C# SDK)
- stdio transport

## Run locally

```bash
git clone https://github.com/Manjit444/IndiaFinMcp.git
cd IndiaFinMcp
dotnet run
```

### Test with the MCP Inspector

```bash
npx @modelcontextprotocol/inspector dotnet run --project .
```

### Use with Claude Desktop

Add this to your `claude_desktop_config.json`:

```json
{
  "mcpServers": {
    "india-fin": {
      "command": "dotnet",
      "args": ["run", "--project", "C:/path/to/IndiaFinMcp"]
    }
  }
}
```

Restart Claude Desktop, then ask a money question.

## How it works

Each tool is a static C# method marked with `[McpServerTool]`. Every parameter has a `[Description]` so the AI knows exactly what to pass. Invalid input throws an exception, which the AI receives as a clear error instead of a wrong number.

## Disclaimer

For learning and estimates only. This is not financial or tax advice.

## Author

Built by [Manjit S](https://smanjit.com) · [LinkedIn](https://linkedin.com/in/manjit-sithuraj)
