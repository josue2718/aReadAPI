using Microsoft.AspNetCore.Mvc;
using eRead.Domain.Entities;
using eRead.Application.UseCases.Autors;
using eRead.Application.Facades;

namespace eReadApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutoresController : ControllerBase
    {
        private readonly AutorFacade _facade;

        public AutoresController(AutorFacade facade)
        {
            _facade = facade;
        }

        //[HttpPost]
        //public async Task<IActionResult> Post([FromBody] Autor autor)
        //{
        //    await _crearAutor.Ejecutar(autor);
        //    return Ok("Autor agregado correctamente.");
        //}

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Autor autor)
        {
            await _facade.CrearAutorAsync(autor);
            return Ok(new { mensaje = "Autor agregado correctamente" });
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var autors = await _facade.GetAutorAllAsync();
            return Ok(autors);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Autor autor)
        {
            if (id != autor.id_autor)
                return BadRequest(new { mensaje = "El ID del autor no coincide con el cuerpo de la solicitud." });

            await _facade.ActualizarAutorAsync(autor);
            return Ok(new { mensaje = "Autor actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _facade.EliminarAutorAsync(id);
            return Ok(new { mensaje = "Autor eliminado correctamente" });
        }

    }
}
