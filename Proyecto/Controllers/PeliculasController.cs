using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto.Data;
using Proyecto.Models;
using Proyecto.Services;
namespace Proyecto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeliculasController : ControllerBase
    {
        private readonly Database _context;
        private readonly CloudinaryService _cloudinaryService;

        public PeliculasController(Database context, CloudinaryService cloudinaryService)
        {
            _context = context;
            _cloudinaryService = cloudinaryService;
        }


        // Obtener todas las películas activas
        [HttpGet("obtener")]
        public async Task<ActionResult<IEnumerable<Pelicula>>> GetPeliculas()
        {
            try
            {
                return await _context.Peliculas
                    .Where(p => p.Estado == "activo")
                    .ToListAsync();
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        // Obtener película por ID
        [HttpGet("obtenerporId")]
        public async Task<ActionResult<Pelicula>> GetPelicula(int id)
        {
            try
            {
                var pelicula = await _context.Peliculas.FindAsync(id);

                if (pelicula == null || pelicula.Estado == "borrado")
                    return NotFound(new { mensaje = "No se encontró la película" });

                return pelicula;
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        // Actualizar película (sin imagen)
        [HttpPut("actualizar")]
        public async Task<IActionResult> ActualizarPelicula(int id, string titulo, int duracion, string genero, string estado, string restriccionEdad, string sipnosis, DateOnly fechaEstreno)
        {
            try
            {
                var peliculaActual = await _context.Peliculas.FindAsync(id);
                if (peliculaActual == null || peliculaActual.Estado.ToLower() == "borrado")
                    return NotFound(new { mensaje = "No se encontró la película" });

                peliculaActual.actualizarDatos(titulo, duracion, genero, estado, restriccionEdad, sipnosis, fechaEstreno, peliculaActual.ImagenUrl);

                _context.Peliculas.Update(peliculaActual);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = $"Película con Id {id} actualizada" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        // Registrar nueva película
        [HttpPost("registrar")]
        public async Task<ActionResult<Pelicula>> PostPelicula(string titulo, int duracion, string genero, string estado, string restriccionEdad, string sipnosis, DateOnly fechaEstreno)
        {
            try
            {
                if (await _context.Peliculas.AnyAsync(p => p.Titulo.ToLower() == titulo.ToLower() && p.Estado == "activo"))
                    return BadRequest(new { mensaje = "Esta película ya fue creada" });

                var nuevaPelicula = new Pelicula
                {
                    Titulo = titulo,
                    Duracion = duracion,
                    Genero = genero,
                    Estado = string.IsNullOrWhiteSpace(estado) ? "activo" : estado,
                    RestriccionEdad = restriccionEdad,
                    Sipnosis = sipnosis,
                    FechaEstreno = fechaEstreno
                };

                _context.Peliculas.Add(nuevaPelicula);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Película creada correctamente", id = nuevaPelicula.IdPelicula });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor" });
            }
        }

        [HttpPost("subirImagen")]
        public async Task<IActionResult> SubirImagen(int id, IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
                return BadRequest(new { mensaje = "No se ha enviado archivo" });

            var pelicula = await _context.Peliculas.FindAsync(id);
            if (pelicula == null || pelicula.Estado == "borrado")
                return NotFound(new { mensaje = "Película no encontrada" });

            try
            {
                var url = await _cloudinaryService.SubirImagenAsync(archivo);

                pelicula.ImagenUrl = url;
                _context.Peliculas.Update(pelicula);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Imagen subida correctamente", url });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al subir imagen", detalle = ex.Message });
            }
        }

    }
}
