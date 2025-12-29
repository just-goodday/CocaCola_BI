using System.ComponentModel.DataAnnotations;

namespace CocaCola_BI_Dashboard.Models
{
    public class DimCanal
    {
        [Key]
        public int Id { get; set; }
        public string NombreCanal { get; set; }
        public string Region { get; set; } 
    }
}
