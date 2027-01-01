# IndiaFinMcp

An MCP (Model Context Protocol) server in C# that gives AI assistants like Claude accurate Indian personal-finance calculators.

LLMs are good at explaining money but bad at arithmetic. IndiaFinMcp does the math in code, so answers about SIPs, loans and tax are exact, in rupees, with Indian number formatting (₹12,54,000).

## Tools

| Tool | What it does | Status |
| --- | --- | --- |
| `CalculateSip` | Future value of a monthly SIP, total invested and gain | ✅ Done |
| `CalculateEmi` | Monthly EMI, total interest and total payment for a loan | ✅ Done |
| `CompareTaxRegimes` | Old vs new income tax regime (FY 2026-27), which saves more, and the deductions the old regime needs to win | ✅ Done |

## Examples

**SIP**

> "If I invest ₹10,450 a month at 12% for 10 years, how much will I have?"

```
Invested: ₹12,54,000
Future value: ₹24,27,943
Gain: ₹11,73,943
```

**EMI**

> "What's the EMI on a ₹20 lakh home loan at 8.5% for 20 years?"

```
Monthly EMI: ₹17,356
Total interest: ₹21,65,552
Total payment: ₹41,65,552
```

**Tax regimes**

> "My salary is ₹19 lakh. Which tax regime should I pick?"

```
New regime tax: ₹1,71,600
Old regime tax: ₹3,82,200 (with ₹0 deductions)
Better: New regime, saves ₹2,10,600 a year
Old regime only wins if your deductions exceed about ₹6,75,000.
```

The deductions input is optional. The break-even figure is found with a binary search over the deduction amount.

## Tech stack

- .NET 10, C#
- [ModelContextProtocol](https://www.nuget.org/packages/ModelContextProtocol) (official C# SDK)
- stdio transport

## Project structure

```
IndiaFinMcp/
├── Program.cs          # host setup, stdio transport, logging to stderr
└── Tools/
    ├── SipTools.cs     # CalculateSip
    ├── EmiTools.cs     # CalculateEmi
    └── TaxTools.cs     # CompareTaxRegimes
```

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

Each tool is a static C# method marked with `[McpServerTool]`. Every parameter has a `[Description]` so the AI knows exactly what to pass. Invalid input throws an exception, which the AI receives as a clear error instead of a wrong number. Logs go to stderr so they never interfere with the stdio transport.

## Limitations

- Tax rules are for FY 2026-27, salaried individuals below 60.
- No marginal relief just above the ₹12 lakh rebate limit, and no surcharge above ₹50 lakh.
- Old-regime deductions are entered as one total (80C, 80D, HRA and so on).

## Roadmap

- PPF and FD maturity calculators
- Home loan prepayment savings
- HTTP transport for remote use

## Disclaimer

For learning and estimates only. This is not financial or tax advice.

## License

MIT

## Author

Built by [Manjit S](https://smanjit.com) · [LinkedIn](https://linkedin.com/in/manjit-sithuraj)