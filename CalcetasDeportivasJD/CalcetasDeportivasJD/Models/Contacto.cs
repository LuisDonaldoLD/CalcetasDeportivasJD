using System.ComponentModel.DataAnnotations;

namespace CalcetasDeportivasJD.Models
{
    public class Contacto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Email no válido")]
        [StringLength(100)]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "Teléfono")]
        public string? Telefono { get; set; }

        [Required(ErrorMessage = "El asunto es obligatorio")]
        [StringLength(200)]
        [Display(Name = "Asunto")]
        public string Asunto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El mensaje es obligatorio")]
        [StringLength(2000)]
        [Display(Name = "Mensaje")]
        public string Mensaje { get; set; } = string.Empty;

        [Display(Name = "Fecha de envío")]
        public DateTime FechaEnvio { get; set; } = DateTime.UtcNow;

        [Display(Name = "Leído")]
        public bool Leido { get; set; } = false;
    }
}