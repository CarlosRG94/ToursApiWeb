using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using ToursApiWeb.Datos;
using ToursApiWeb.DTOs;
using ToursApiWeb.Entidades;
using ToursApiWeb.Servicios;

namespace ToursApiWeb.Controllers
{
    [ApiController]
    [Route("api/tours")]
    public class ToursController: ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IMapper mapper;
        private readonly IServicioUsuarios servicioUsuarios;
        private readonly IS3Service s3Service;

        public ToursController(ApplicationDbContext context, IMapper mapper, IServicioUsuarios servicioUsuarios,
            IS3Service s3Service)
        {
            this.context = context;
            this.mapper = mapper;
            this.servicioUsuarios = servicioUsuarios;
            this.s3Service = s3Service;
        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<TourDTO>>> Get()
        {

            var tours = await context.Tours
                .Include(x => x.Usuario)
                .OrderByDescending(x => x.FechaPublicacion)
                .ToListAsync();

            return mapper.Map<List<TourDTO>>(tours);
        }

        [HttpGet("{id}", Name = "ObtenerTour")]
        [AllowAnonymous]
        public async Task<ActionResult<TourDTO>> Get(int id)
        {
            var tour = await context.Tours
                .Include(x => x.Usuario)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (tour == null)
            {
                return NotFound();
            }

            return mapper.Map<TourDTO>(tour);
        }

        [HttpGet("{id}/url")]
        [Authorize(Policy = "esadmin")]
        public async Task<ActionResult<string>> GetTourUrl(int id)
        {
            var tour = await context.Tours.FindAsync(id);

            if (tour == null)
                return NotFound();

            var key = $"{tour.CarpetaS3}/index.html";

            var url = s3Service.GeneratePresignedUrl(key);

            return Ok(new { signedUrl = url });
        }



        [HttpPost]
        [Authorize(Policy = "esadmin")]
        public async Task<ActionResult> Post(TourCreacionDTO tourCreacionDTO)
        {
            var usuario = await servicioUsuarios.ObtenerUsuario();

            if (usuario is null)
            {
                return NotFound();
            }

            var tour = mapper.Map<Tour>(tourCreacionDTO);
            tour.FechaPublicacion = DateTime.UtcNow;
            tour.CarpetaS3 = $"tours/{Guid.NewGuid()}";
            tour.UsuarioId = usuario.Id;
            context.Add(tour);
            await context.SaveChangesAsync();

            var tourDTO = mapper.Map<TourDTO>(tour);

            return CreatedAtRoute("ObtenerTour", new { id = tour.Id}, tourDTO);
        }

        [HttpPatch("{id}")]
        [Authorize(Policy = "esadmin")]
        public async Task<ActionResult> Patch(int id, JsonPatchDocument<TourPatchDTO> patchDoc)
        {
            if (patchDoc is null)
            {
                return BadRequest();
            }

            var usuario = await servicioUsuarios.ObtenerUsuario();

            if (usuario is null)
            {
                return NotFound();
            }

            var tourDB = await context.Tours.FirstOrDefaultAsync(x => x.Id == id);

            if (tourDB is null)
            {
                return NotFound();
            }

            if (tourDB.UsuarioId != usuario.Id)
            {
                return Forbid();
            }

            var tourPatchDTO = mapper.Map<TourPatchDTO>(tourDB);

            patchDoc.ApplyTo(tourPatchDTO, ModelState);

            var esValido = TryValidateModel(tourPatchDTO);

            if (!esValido)
            {
                return ValidationProblem();
            }

            mapper.Map(tourPatchDTO, tourDB);
            await context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "esadmin")]
        public async Task<ActionResult> Delete(int id)
        {
            var usuario = await servicioUsuarios.ObtenerUsuario();

            if (usuario is null)
            {
                return NotFound();
            }

            var tourDB = await context.Tours.FirstOrDefaultAsync(x => x.Id == id);
            if (tourDB is null)
            {
                return NotFound();
            }

            if (tourDB.UsuarioId != usuario.Id)
            {
                return Forbid();
            }

            context.Remove(tourDB);
            await context.SaveChangesAsync();

            return NoContent();
        }
    }
}
