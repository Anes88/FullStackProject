using KpiDashboard.Api.Models;

namespace KpiDashboard.Api.Data;

public static class SeedData
{
    public static void EnsureSeeded(AppDbContext db)
    {
        db.Database.EnsureCreated();
        if (db.Sales.Any()) return;

        var regions = new[] { "Piemonte", "Lombardia", "Veneto", "Emilia-Romagna", "Lazio" };
        var products = new[] { "Portale Report", "Modulo KPI", "Gestione Admin", "App Mobile" };
        var rng = new Random(42); // seed fisso: dati riproducibili
        var sales = new List<Sale>();

        for (var month = 1; month <= 12; month++)
        foreach (var region in regions)
        {
            var orders = rng.Next(20, 120);
            sales.Add(new Sale
            {
                Date = new DateTime(2026, month, 1),
                Region = region,
                Product = products[rng.Next(products.Length)],
                Orders = orders,
                Revenue = orders * rng.Next(80, 400)
            });
        }

        db.Sales.AddRange(sales);
        db.SaveChanges();
    }
}
