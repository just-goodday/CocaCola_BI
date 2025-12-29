using System.ComponentModel.DataAnnotations;

namespace CocaCola_BI_Dashboard.Models
{
    public class DimCliente
    {
        [Key]
        public int Id { get; set; }
        public string Segmento { get; set; } 
        public string NivelSocioeconomico { get; set; } 
    }
}
