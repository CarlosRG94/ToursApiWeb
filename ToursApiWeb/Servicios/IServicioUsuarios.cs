using ToursApiWeb.Entidades;

namespace ToursApiWeb.Servicios
{
    public interface IServicioUsuarios
    {
        Task<Usuario?> ObtenerUsuario();
    }
}