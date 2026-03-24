using System.ComponentModel.DataAnnotations;

namespace ToursApiWeb.DTOs
{
    public class TourCreacionDTO
    {
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(50, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string Title { get; set; }
        public string? Description { get; set; }
        public string? MiniaturaUrl { get; set; }
    }
}
