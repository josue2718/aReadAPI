using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.UseCases.Categorias;
using eRead.Application.UsesCases.Categorias;
using eRead.Application.UsesCases.Libros;
using eRead.Domain.Entities;

namespace eRead.Application.Facades
{
    public class CategoriaFacade
    {
        private readonly CrearCategoria _createCategoria;
        private readonly GetCategoria _getCategoria;
        private readonly ActualizarCategoria _actualizarCategoria;
        private readonly EliminarCategoria _eliminarCategoria;

        public CategoriaFacade(CrearCategoria createCategoria, GetCategoria getCategorias, ActualizarCategoria actualizarCategoria, EliminarCategoria eliminarCategoria)
        {
            _createCategoria = createCategoria;
            _getCategoria = getCategorias;
            _actualizarCategoria = actualizarCategoria;
            _eliminarCategoria = eliminarCategoria;
            _eliminarCategoria = eliminarCategoria;
        }

        public async Task CrearCategoriaAsync(Categoria libro)
        {
            await _createCategoria.Ejecutar(libro);
        }

        public async Task ActualizarCategoriaAsync(Categoria libro)
        {
            await _actualizarCategoria.Ejecutar(libro);
        }
        public async Task EliminarCategoriaAsync(int id)
        {
            await _eliminarCategoria.Ejecutar(id);
        }
        public async Task<IEnumerable<Categoria>> GetCategoriaAllAsync()
        {
            return await _getCategoria.Ejecutar();
        }
    }
}
