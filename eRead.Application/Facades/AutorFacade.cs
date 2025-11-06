using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.UseCases.Autors;
using eRead.Application.UsesCases.Autors;
using eRead.Application.UsesCases.Libros;
using eRead.Domain.Entities;

namespace eRead.Application.Facades
{
    public class AutorFacade
    {
        private readonly CrearAutor _createAutor;
        private readonly GetAutor _getAutor;
        private readonly ActualizarAutor _actualizarAutor;
        private readonly EliminarAutor _eliminarAutor;

        public AutorFacade(CrearAutor createAutor, GetAutor getAutors, ActualizarAutor actualizarAutor, EliminarAutor eliminarAutor)
        {
            _createAutor = createAutor;
            _getAutor = getAutors;
            _actualizarAutor = actualizarAutor;
            _eliminarAutor = eliminarAutor;
            _eliminarAutor = eliminarAutor;
        }

        public async Task CrearAutorAsync(Autor libro)
        {
            await _createAutor.Ejecutar(libro);
        }

        public async Task ActualizarAutorAsync(Autor libro)
        {
            await _actualizarAutor.Ejecutar(libro);
        }
        public async Task EliminarAutorAsync(int id)
        {
            await _eliminarAutor.Ejecutar(id);
        }
        public async Task<IEnumerable<Autor>> GetAutorAllAsync()
        {
            return await _getAutor.Ejecutar();
        }
    }
}
