using System.ComponentModel.DataAnnotations;

namespace CocaCola_BI_Dashboard.Models
{
    public class DimProveedor
    {
        [Key]
        public int Id { get; set; }
        public string Nombre { get; set; } 
        public string Tipo { get; set; }
        public string Pais { get; set; }
    }
}
