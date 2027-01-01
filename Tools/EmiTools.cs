using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
public static class EmiTools{
    [McpServerTool,Description("Calculates the monthly EMI, total interest and total payment for an Indian loan (home, car, personal)")]
    public static string CalculateEmi(
        [Description("Loan amount in rupees, e.g. 2000000")] decimal loanAmount,
        [Description("Annual interest rate in percent, e.g. 8.5")] double annualInterestPercent,
        [Description("Loan tenure in years, e.g. 20")] int tenureYears
    )
    {
        if(loanAmount <=0 || annualInterestPercent <=0 || tenureYears <= 0)
        {
            throw new ArgumentException("Amount, Intrest and years must all be greater than zero.");

        }
        double r = annualInterestPercent / 12 / 100;
        int n = tenureYears * 12;
        double pow = Math.Pow(1 + r, n);
        double emi = (double)loanAmount * r * pow / (pow - 1);   
        double totalPayment = emi * n;
        double totalInterest = totalPayment - (double)loanAmount;

        return $"Monthly EMI: ₹{emi:N0}\n" +
       $"Total interest: ₹{totalInterest:N0}\n" +
       $"Total payment: ₹{totalPayment:N0}";
        }

}