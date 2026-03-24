using AutoMapper;
using ToursApiWeb.DTOs;
using ToursApiWeb.Entidades;

namespace ToursApiWeb.Utilidades
{
    public class AutoMapperProfiles: Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<TourCreacionDTO, Tour>();
            CreateMap<Tour,TourDTO>();
            CreateMap<TourCreacionDTO,TourDTO>();
            CreateMap<Tour,TourPatchDTO>();
            CreateMap<Usuario, UsuarioDTO>();
        }
    }
}
