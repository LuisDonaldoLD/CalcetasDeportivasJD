using System.ComponentModel.DataAnnotations;

namespace CalcetasDeportivasJD.Models
{
    public class CarritoItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductoId { get; set; }

        public Producto? Producto { get; set; }

        [Required]
        [Range(1, 999)]
        public int Cantidad { get; set; } = 1;

        [Required]
        [StringLength(100)]
        public string SessionId { get; set; } = string.Empty;

        public DateTime FechaAgregado { get; set; } = DateTime.UtcNow;
    }
}
