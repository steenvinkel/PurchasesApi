using System;

namespace Business.Models;

public sealed class UserSettings
{
    public DateOnly? BirthDate { get; init; }
    public int PensionAge { get; init; } = 65;
    public DashboardSettings Dashboard { get; init; } = new();
}

public sealed class DashboardSettings
{
    public decimal[] ReturnRates { get; init; } = [0, 0.05m];
    public decimal AnnualWithdrawalRate { get; init; } = 0.04m;
    public int[] PeriodsInMonths { get; init; } = [0, 1, 3, 6, 12, 24];
    public int DefaultPeriodInMonths { get; init; }
}
