using KpiDashboard.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KpiDashboard.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Sale> Sales => Set<Sale>();
}
