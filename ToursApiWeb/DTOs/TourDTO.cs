using System.ComponentModel.DataAnnotations;

namespace ToursApiWeb.DTOs
{
    public class TourDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(50, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string Title { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public required string UsuarioEmail { get; set; }
    }
}
