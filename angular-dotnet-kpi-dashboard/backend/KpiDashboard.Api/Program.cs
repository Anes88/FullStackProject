using KpiDashboard.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// SQLite locale di default. Per Postgres online gratuito (Neon/Supabase)
// vedi README: sostituire con UseNpgsql(connectionString).
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=kpi.db"));

builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    SeedData.EnsureSeeded(scope.ServiceProvider.GetRequiredService<AppDbContext>());

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/api/kpi/summary", async (AppDbContext db) =>
{
    // SQLite/EF Core non supporta Sum su decimal: aggreghiamo in double
    // lato database e convertiamo il risultato in decimal.
    var totalRevenue = (decimal)await db.Sales.SumAsync(s => (double)s.Revenue);
    var totalOrders = await db.Sales.SumAsync(s => s.Orders);
    var lastMonth = await db.Sales.MaxAsync(s => s.Date);
    var current = (decimal)await db.Sales.Where(s => s.Date == lastMonth).SumAsync(s => (double)s.Revenue);
    var previous = (decimal)await db.Sales.Where(s => s.Date == lastMonth.AddMonths(-1)).SumAsync(s => (double)s.Revenue);
    return Results.Ok(new
    {
        totalRevenue,
        totalOrders,
        averageTicket = totalOrders == 0 ? 0 : totalRevenue / totalOrders,
        monthChangePercent = previous == 0 ? 0 : (current - previous) / previous * 100
    });
});

app.MapGet("/api/kpi/monthly", async (AppDbContext db) =>
{
    // Sum decimal non supportato da SQLite: double in query, decimal in output.
    var rows = await db.Sales.GroupBy(s => s.Date)
        .Select(g => new { month = g.Key, revenue = g.Sum(s => (double)s.Revenue), orders = g.Sum(s => s.Orders) })
        .OrderBy(x => x.month).ToListAsync();
    return rows.Select(x => new { x.month, revenue = Math.Round((decimal)x.revenue, 2), x.orders });
});

app.MapGet("/api/kpi/by-region", async (AppDbContext db) =>
{
    var rows = await db.Sales.GroupBy(s => s.Region)
        .Select(g => new { region = g.Key, revenue = g.Sum(s => (double)s.Revenue), orders = g.Sum(s => s.Orders) })
        .OrderByDescending(x => x.revenue).ToListAsync();
    return rows.Select(x => new { x.region, revenue = Math.Round((decimal)x.revenue, 2), x.orders });
});

app.MapGet("/api/sales", async (AppDbContext db, string? region, int? month) =>
{
    var q = db.Sales.AsQueryable();
    if (!string.IsNullOrWhiteSpace(region)) q = q.Where(s => s.Region == region);
    if (month.HasValue) q = q.Where(s => s.Date.Month == month.Value);
    return await q.OrderBy(s => s.Date).ToListAsync();
});

app.Run("http://localhost:5000");
