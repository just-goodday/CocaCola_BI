using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CocaCola_BI_Dashboard.Models
{
    public class FactVenta
    {
        [Key]
        public int Id { get; set; }

        // --- MÉTRICAS (Dinero) ---
        public int CantidadVendida { get; set; }

        [Column(TypeName = "decimal(18,2)")] // <--- AGREGA ESTO
        public decimal IngresoTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")] // <--- AGREGA ESTO
        public decimal CostoOperativo { get; set; }

        // --- RELACIONES (Igual que antes) ---
        public int ProductoId { get; set; }
        [ForeignKey("ProductoId")]
        public DimProducto Producto { get; set; }

        public int CanalId { get; set; }
        [ForeignKey("CanalId")]
        public DimCanal Canal { get; set; }

        public int ClienteId { get; set; }
        [ForeignKey("ClienteId")]
        public DimCliente Cliente { get; set; }

        public int ProveedorId { get; set; }
        [ForeignKey("ProveedorId")]
        public DimProveedor Proveedor { get; set; }

        public int TiempoId { get; set; }
        [ForeignKey("TiempoId")]
        public DimTiempo Tiempo { get; set; }
    }
}
