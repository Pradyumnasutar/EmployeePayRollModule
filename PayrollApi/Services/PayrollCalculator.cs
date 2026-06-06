namespace PayrollApi.Services;

/// <summary>
/// Pure calculation logic used by unit tests and as a reference for stored procedure rules.
/// </summary>
public static class PayrollCalculator
{
    private const decimal PfRate = 0.12m;
    private const decimal ProfessionalTaxAmount = 200m;

    public static (decimal GrossPay, decimal PfDeduction, decimal ProfessionalTax, decimal NetPay) Calculate(
        decimal basicSalary,
        int totalWorkingDays,
        int daysPresent)
    {
        var grossPay = totalWorkingDays == 0 || daysPresent == 0
            ? 0m
            : Math.Round((basicSalary / totalWorkingDays) * daysPresent, 2);

        var pfDeduction = Math.Round(basicSalary * PfRate, 2);
        var professionalTax = ProfessionalTaxAmount;
        var netPay = Math.Round(grossPay - pfDeduction - professionalTax, 2);

        return (grossPay, pfDeduction, professionalTax, netPay);
    }
}
