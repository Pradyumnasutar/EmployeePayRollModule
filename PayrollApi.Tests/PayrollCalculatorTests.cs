using PayrollApi.Services;

namespace PayrollApi.Tests;

public class PayrollCalculatorTests
{
    [Fact]
    public void Calculate_MatchesAssessmentExample_ForRaviSharma()
    {
        var result = PayrollCalculator.Calculate(
            basicSalary: 30000m,
            totalWorkingDays: 26,
            daysPresent: 24);

        Assert.Equal(27692.31m, result.GrossPay);
        Assert.Equal(3600m, result.PfDeduction);
        Assert.Equal(200m, result.ProfessionalTax);
        Assert.Equal(23892.31m, result.NetPay);
    }

    [Fact]
    public void Calculate_ReturnsZeroGross_WhenDaysPresentIsZero()
    {
        var result = PayrollCalculator.Calculate(30000m, 26, 0);

        Assert.Equal(0m, result.GrossPay);
        Assert.Equal(3600m, result.PfDeduction);
        Assert.Equal(200m, result.ProfessionalTax);
        Assert.Equal(-3800m, result.NetPay);
    }

    [Fact]
    public void Calculate_ReturnsZeroGross_WhenWorkingDaysIsZero()
    {
        var result = PayrollCalculator.Calculate(30000m, 0, 0);

        Assert.Equal(0m, result.GrossPay);
        Assert.Equal(3600m, result.PfDeduction);
        Assert.Equal(-3800m, result.NetPay);
    }

    [Fact]
    public void Calculate_FullAttendance_ReturnsFullProRatedGrossMinusDeductions()
    {
        var result = PayrollCalculator.Calculate(45000m, 26, 26);

        Assert.Equal(45000m, result.GrossPay);
        Assert.Equal(5400m, result.PfDeduction);
        Assert.Equal(39400m, result.NetPay);
    }
}
