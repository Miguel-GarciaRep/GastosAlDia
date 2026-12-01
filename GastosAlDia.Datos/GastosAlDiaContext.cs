using GastosAlDia.Modelos;
using Microsoft.EntityFrameworkCore;

namespace GastosAlDia.Datos;

public class GastosAlDiaContext : DbContext
{
    private static readonly string RutaBd = ObtenerRutaBd();

    public DbSet<CategoriaGasto> CategoriasGasto => Set<CategoriaGasto>();
    public DbSet<Gasto> Gastos => Set<Gasto>();

    private static string ObtenerRutaBd()
    {
        var carpeta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GastosAlDia");
        Directory.CreateDirectory(carpeta);
        return Path.Combine(carpeta, "gastosaldia.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={RutaBd}");
}
