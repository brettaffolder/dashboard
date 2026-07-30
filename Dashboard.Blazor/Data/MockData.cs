namespace Dashboard.Blazor.Data;

public class MockData
{
    private static readonly Random _random = new();
    public const int MaxRevenue = 100;

    public record StatItem(string Label, double Value, double Change, string Icon);
    public record TrendPoint(string Month, int Value);
    public record ActivityItem(string Time, string Description);

    public record AnalyticsMetric(string Name, double Value, double Change, double Percentage);
    public record TrafficSource(string Source, int Count, double Percentage);
    public record DeviceItem(string Name, string Icon, double Percentage);
    public record PageItem(string Url, int Views, int Unique, string AvgTime);

    public IEnumerable<StatItem> GetStats() => new[]
    {
        new StatItem("Total Revenue", 45280, 12.5, "💰"),
        new StatItem("Active Users", 8420, 8.3, "👥"),
        new StatItem("Orders", 1247, -3.2, "📦"),
        new StatItem("Conversion Rate", 4.2, 1.8, "📈")
    };

    public IEnumerable<TrendPoint> GetRevenueTrend() => new[]
    {
        new TrendPoint("Jan", 45),
        new TrendPoint("Feb", 52),
        new TrendPoint("Mar", 48),
        new TrendPoint("Apr", 61),
        new TrendPoint("May", 55),
        new TrendPoint("Jun", 73)
    };

    public IEnumerable<ActivityItem> GetRecentActivity() => new[]
    {
        new ActivityItem("2 min ago", "New order #10234 received"),
        new ActivityItem("15 min ago", "User signup: john@example.com"),
        new ActivityItem("32 min ago", "Payment processed successfully"),
        new ActivityItem("1 hour ago", "Inventory alert: Low stock"),
        new ActivityItem("2 hours ago", "Report exported by admin")
    };

    // Analytics page data
    public IEnumerable<AnalyticsMetric> GetAnalyticsMetrics() => new[]
    {
        new AnalyticsMetric("Sessions", 12847, 15.3, 72),
        new AnalyticsMetric("Bounce Rate", 42.8, -5.1, 65),
        new AnalyticsMetric("Avg Session Duration", 42.2, 8.7, 58),
        new AnalyticsMetric("Pages / Session", 3.8, 2.1, 48)
    };

    public IEnumerable<TrafficSource> GetTrafficSources() => new[]
    {
        new TrafficSource("Organic Search", 8420, 45),
        new TrafficSource("Direct", 4210, 22),
        new TrafficSource("Referral", 2890, 15),
        new TrafficSource("Social", 2100, 11),
        new TrafficSource("Email", 1340, 7)
    };

    public List<DeviceItem> GetDevices() => new()
    {
        new DeviceItem("Desktop", "💻", 58),
        new DeviceItem("Mobile", "📱", 35),
        new DeviceItem("Tablet", "🖊️", 7)
    };

    public IEnumerable<PageItem> GetTopPages() => new[]
    {
        new PageItem("/products/dashboard", 8420, 4210, "2m 45s"),
        new PageItem("/pricing", 6230, 3890, "1m 52s"),
        new PageItem("/features/analytics", 4120, 2100, "3m 12s"),
        new PageItem("/blog/getting-started", 3850, 1920, "4m 08s"),
        new PageItem("/contact", 2100, 1650, "0m 42s")
    };
}
