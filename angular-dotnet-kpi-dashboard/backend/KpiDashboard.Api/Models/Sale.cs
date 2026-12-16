namespace KpiDashboard.Api.Models;

public class Sale
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Region { get; set; } = "";
    public string Product { get; set; } = "";
    public int Orders { get; set; }
    public decimal Revenue { get; set; }
}
