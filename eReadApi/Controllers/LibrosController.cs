using Microsoft.AspNetCore.Mvc;
using eRead.Domain.Entities;
using eRead.Application.UseCases.Libros;
using eRead.Application.Facades;

namespace eReadApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrosController : ControllerBase
    {
        private readonly LibraryFacade _facade;

        public LibrosController(LibraryFacade facade)
        {
            _facade = facade;
        }

        //[HttpPost]
        //public async Task<IActionResult> Post([FromBody] Libro libro)
        //{
        //    await _crearLibro.Ejecutar(libro);
        //    return Ok("Libro agregado correctamente.");
        //}

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Libro libro)
        {
            await _facade.CrearLibroAsync(libro);
            return Ok(new { mensaje = "Libro agregado correctamente" });
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int? idAutor = null, [FromQuery] int? idCategoria = null)
        {
            // Pasamos los filtros al facade
            var libros = await _facade.GetLibroAllAsync(idAutor, idCategoria);
            return Ok(libros);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Libro libro)
        {
            if (id != libro.id_libro)
                return BadRequest(new { mensaje = "El ID del libro no coincide con el cuerpo de la solicitud." });

            await _facade.ActualizarLibroAsync(libro);
            return Ok(new { mensaje = "Libro actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _facade.EliminarLibroAsync(id);
            return Ok(new { mensaje = "Libro eliminado correctamente" });
        }

    }
}
