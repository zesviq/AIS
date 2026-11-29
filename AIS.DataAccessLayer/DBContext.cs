using AIS.Core;
using Microsoft.EntityFrameworkCore;

namespace AIS.DataAccessLayer;

public class DBContext : DbContext
{
    public DbSet<Passport> Passports { get; set; }
    public DbSet<Visa> Visas { get; set; }

    protected override void OnConfiguring(
    DbContextOptionsBuilder options)
{
    string databasePath = Path.Combine(
        AppContext.BaseDirectory,
        "AIS.mdf"
    );

    string connectionString =
        $@"Data Source=(LocalDB)\MSSQLLocalDB;
        AttachDbFilename={databasePath};
        Integrated Security=True";

    options.UseSqlServer(connectionString);
}
}