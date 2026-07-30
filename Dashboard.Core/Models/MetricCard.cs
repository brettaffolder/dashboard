namespace Dashboard.Core.Models;

public class MetricCard
{
    public string Title { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Delta { get; set; } = string.Empty;
    public bool IsPositive { get; set; } = true;
}
