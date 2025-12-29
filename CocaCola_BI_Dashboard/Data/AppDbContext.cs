using CocaCola_BI_Dashboard.Models;
using Microsoft.EntityFrameworkCore;

namespace CocaCola_BI_Dashboard.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<DimProducto> DimProductos { get; set; }
        public DbSet<DimCanal> DimCanales { get; set; }
        public DbSet<DimCliente> DimClientes { get; set; }
        public DbSet<DimProveedor> DimProveedores { get; set; } 
        public DbSet<DimTiempo> DimTiempos { get; set; }    

        public DbSet<FactVenta> FactVentas { get; set; }
    }
}
