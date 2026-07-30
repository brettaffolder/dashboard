namespace Dashboard.Core.Models;

public class TableRow
{
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Now;
    public decimal Amount { get; set; } = 0.00m;
}
