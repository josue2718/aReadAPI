using Microsoft.AspNetCore.Mvc;
using eRead.Domain.Entities;
using eRead.Application.UseCases.Categorias;
using eRead.Application.Facades;

namespace eReadApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly CategoriaFacade _facade;

        public CategoriasController(CategoriaFacade facade)
        {
            _facade = facade;
        }

        //[HttpPost]
        //public async Task<IActionResult> Post([FromBody] Categoria categoria)
        //{
        //    await _crearCategoria.Ejecutar(categoria);
        //    return Ok("Categoria agregado correctamente.");
        //}

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Categoria categoria)
        {
            await _facade.CrearCategoriaAsync(categoria);
            return Ok(new { mensaje = "Categoria agregado correctamente" });
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var categorias = await _facade.GetCategoriaAllAsync();
            return Ok(categorias);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Categoria categoria)
        {
            if (id != categoria.id_categoria)
                return BadRequest(new { mensaje = "El ID del categoria no coincide con el cuerpo de la solicitud." });

            await _facade.ActualizarCategoriaAsync(categoria);
            return Ok(new { mensaje = "Categoria actualizado correctamente" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _facade.EliminarCategoriaAsync(id);
            return Ok(new { mensaje = "Categoria eliminado correctamente" });
        }

    }
}
