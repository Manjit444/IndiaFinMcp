using System.ComponentModel;
using ModelContextProtocol.Server;

[McpServerToolType]
public static class TaxTools
{
    // (slab width, rate) — FY 2026-27, individuals below 60
    private static readonly (decimal Width, decimal Rate)[] NewSlabs =
    {
        (400000, 0.00m), (400000, 0.05m), (400000, 0.10m), (400000, 0.15m),
        (400000, 0.20m), (400000, 0.25m), (decimal.MaxValue, 0.30m)
    };

    private static readonly (decimal Width, decimal Rate)[] OldSlabs =
    {
        (250000, 0.00m), (250000, 0.05m), (500000, 0.20m), (decimal.MaxValue, 0.30m)
    };

    private const decimal NewStdDeduction = 75000;
    private const decimal OldStdDeduction = 50000;
    private const decimal NewRebateLimit = 1200000;
    private const decimal OldRebateLimit = 500000;
    private const decimal Cess = 0.04m;

    [McpServerTool, Description("Compares income tax under India's old and new regimes for a salaried person (FY 2026-27, age below 60), says which saves more, and how much in deductions the old regime would need to win.")]
    public static string CompareTaxRegimes(
        [Description("Annual gross salary in rupees, e.g. 1900000")] decimal annualSalary,
        [Description("Optional: total old-regime deductions like 80C, 80D and HRA in rupees. Leave empty if unknown.")] decimal oldRegimeDeductions = 0)
    {
        if (annualSalary <= 0)
            throw new ArgumentException("Annual salary must be greater than zero.");
        if (oldRegimeDeductions < 0)
            throw new ArgumentException("Deductions cannot be negative.");

        decimal newTax = NewRegimeTax(annualSalary);
        decimal oldTax = OldRegimeTax(annualSalary, oldRegimeDeductions);

        string better = newTax < oldTax ? "New regime"
                      : oldTax < newTax ? "Old regime"
                      : "Both are the same";
        decimal saving = Math.Abs(newTax - oldTax);
        decimal breakEven = BreakEvenDeductions(annualSalary, newTax);

        return $"New regime tax: ₹{newTax:N0}\n" +
               $"Old regime tax: ₹{oldTax:N0} (with ₹{oldRegimeDeductions:N0} deductions)\n" +
               $"Better: {better}" + (saving > 0 ? $", saves ₹{saving:N0} a year" : "") + "\n" +
               $"Old regime only wins if your deductions exceed about ₹{breakEven:N0}.";
    }

    private static decimal NewRegimeTax(decimal salary)
    {
        decimal taxable = Math.Max(0, salary - NewStdDeduction);
        if (taxable <= NewRebateLimit) return 0;                 // 87A rebate
        return Math.Round(SlabTax(taxable, NewSlabs) * (1 + Cess));
    }

    private static decimal OldRegimeTax(decimal salary, decimal deductions)
    {
        decimal taxable = Math.Max(0, salary - OldStdDeduction - deductions);
        if (taxable <= OldRebateLimit) return 0;                 // 87A rebate
        return Math.Round(SlabTax(taxable, OldSlabs) * (1 + Cess));
    }

    // Binary search: smallest deductions where old regime tax <= new regime tax
    private static decimal BreakEvenDeductions(decimal salary, decimal newTax)
    {
        decimal low = 0, high = salary;
        while (high - low > 1000)
        {
            decimal mid = (low + high) / 2;
            if (OldRegimeTax(salary, mid) <= newTax) high = mid;
            else low = mid;
        }
        return Math.Round(high / 1000) * 1000;
    }

    private static decimal SlabTax(decimal income, (decimal Width, decimal Rate)[] slabs)
    {
        decimal tax = 0, remaining = income;
        foreach (var (width, rate) in slabs)
        {
            decimal portion = Math.Min(remaining, width);
            tax += portion * rate;
            remaining -= portion;
            if (remaining <= 0) break;
        }
        return tax;
    }
}