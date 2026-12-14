using AIS.Core;
using Microsoft.EntityFrameworkCore;

namespace AIS.DataAccessLayer;

public class DBContext : DbContext
{
    /// <summary>
    /// Представляет таблицу паспортов в базе данных. Каждая запись соответствует одному паспорту.
    /// </summary>
    public DbSet<Passport> Passports { get; set; }

    /// <summary>
    /// Представляет таблицу виз в базе данных. Каждая запись соответствует одной визе.
    /// </summary>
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

    // это сделано чтобы было каскадное удаление виз при удалении паспорта
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Visa>()
            .HasOne(v => v.Passport)
            .WithMany(p => p.Visas)
            .HasForeignKey(v => v.PassportId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}