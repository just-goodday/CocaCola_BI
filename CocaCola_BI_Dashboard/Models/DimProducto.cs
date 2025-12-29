using System.ComponentModel.DataAnnotations;

namespace CocaCola_BI_Dashboard.Models
{
    public class DimProducto
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }    
        public string Categoria { get; set; }
        public bool EsSaludable { get; set; } 
    }
}
