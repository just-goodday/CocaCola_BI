using System.ComponentModel.DataAnnotations;

namespace CocaCola_BI_Dashboard.Models
{
    public class DimTiempo
    {
        [Key]
        public int Id { get; set; }
        public int Anio { get; set; }      
        public int Trimestre { get; set; }
        public string Mes { get; set; }   
    }
}
