using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using ToursApiWeb.Controllers;

namespace ToursApiWeb.Entidades
{
    public class Tour
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El campo {0} es requerido")]
        [StringLength(50, ErrorMessage = "El campo {0} debe tener {1} caracteres o menos")]
        public required string Title { get; set; }
        public string? Description { get; set; }
        public string? MiniaturaUrl { get; set; }
        public required string CarpetaS3 { get; set; }
        public DateTime FechaPublicacion { get; set; }
        public required string UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
    }
}
