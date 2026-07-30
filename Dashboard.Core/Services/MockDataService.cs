using Dashboard.Core.Models;

namespace Dashboard.Core.Services;

public static class MockDataService
{
    public static List<MetricCard> GetMetrics() =>
    [
        new() { Title = "Total Revenue", Value = "$48.2k", Delta = "+22%", IsPositive = true },
        new() { Title = "Active Users", Value = "2.1M", Delta = "+4%", IsPositive = true },
        new() { Title = "Conversion Rate", Value = "56%", Delta = "+8pts", IsPositive = true },
        new() { Title = "API Errors", Value = "1.3%", Delta = "Stable", IsPositive = false }
    ];

    public static List<ChartPoint> GetRevenueData() =>
    [
        new() { Period = 1, Revenue = 12000, Users = 15000 },
        new() { Period = 2, Revenue = 19000, Users = 18000 },
        new() { Period = 3, Revenue = 15000, Users = 22000 },
        new() { Period = 4, Revenue = 24000, Users = 19000 },
        new() { Period = 5, Revenue = 28000, Users = 24000 },
        new() { Period = 6, Revenue = 32000, Users = 28000 }
    ];

    public static List<TableRow> GetTransactions() =>
    [
        new() { Name = "Acme Corp", Status = "Completed", Date = DateTime.Today.AddDays(-2), Amount = 1250.00m },
        new() { Name = "TechStart Inc", Status = "Pending", Date = DateTime.Today.AddDays(-1), Amount = 890.50m },
        new() { Name = "Global Solutions", Status = "Completed", Date = DateTime.Today, Amount = 2100.00m },
        new() { Name = "Local Shop", Status = "Failed", Date = DateTime.Today.AddDays(-3), Amount = 450.00m }
    ];
}
