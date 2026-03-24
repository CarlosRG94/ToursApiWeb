using System.ComponentModel.DataAnnotations;

namespace ToursApiWeb.DTOs
{
    public class EditarClaimDTO
    {
        [EmailAddress]
        [Required]
        public required string Email { get; set; }
    }
}
