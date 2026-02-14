using Microsoft.EntityFrameworkCore;

namespace _4rps
{
  public class AstronomicalObject
  {
    public int Id { get; set; }
    public string? name { get; set; }
    public string? type { get; set; } 
    public double weight { get; set; }
    public double distanceFromEarth { get; set; }
  }

  public class AstronomyContext : DbContext // контекст базы данных
  {
    public DbSet<AstronomicalObject> Objects { get; set; }
    // таблица AstronomicalObjects в базе данных
    // через  DbSet выполняются операции Create, Read, Update, Delete
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
      optionsBuilder.UseSqlite("Data Source=astronomy.db"); // строка подключения к SQLite-базе
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.Entity<AstronomicalObject>().ToTable("AstronomicalObjects"); // переименовывание таблицы в AstronomicalObjects
    }
  }

}
