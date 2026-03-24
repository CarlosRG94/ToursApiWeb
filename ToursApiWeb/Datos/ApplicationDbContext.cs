using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ToursApiWeb.Entidades;

namespace ToursApiWeb.Datos
{
    public class ApplicationDbContext: IdentityDbContext
    {
        //Constructor AppDbContext
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        //Crear tabla autores
        public DbSet<Tour> Tours { get; set; }
    }
}
