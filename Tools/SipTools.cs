using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
public static class SipTools
{
    [McpServerTool, Description("Calculates the future value of a monthly SIP (Systematic Investment Plan) in Indian rupees.")]
    public static string CalculateSip(
        [Description("Monthly investment amount in rupees, e.g. 5000")] decimal monthlyAmount,
        [Description("Expected annual return in percent, e.g. 12")] double annualReturnPercent,
        [Description("Investment period in years, e.g. 10")] int years)
    {
        if (monthlyAmount <= 0 || years <= 0 || annualReturnPercent <= 0)
            throw new ArgumentException("Amount, return and years must all be greater than zero.");

        double r = annualReturnPercent / 12 / 100;   // monthly rate
        int n = years * 12;                          // number of months
        double fv = (double)monthlyAmount * ((Math.Pow(1 + r, n) - 1) / r) * (1 + r);

        decimal invested = monthlyAmount * n;
        decimal futureValue = (decimal)Math.Round(fv, 0);

        return $"Invested: ₹{invested:N0}\nFuture value: ₹{futureValue:N0}\nGain: ₹{futureValue - invested:N0}";
    }
}