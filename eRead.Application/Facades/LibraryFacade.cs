using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.UseCases.Libros;
using eRead.Application.UsesCases.Libros;
using eRead.Domain.Entities;

namespace eRead.Application.Facades
{
    public class LibraryFacade
    {
        private readonly CrearLibro _createLibro;
        private readonly GetLibros _getLibro;
        private readonly ActualizarLibro _actualizarLibro;
        private readonly EliminarLibro _eliminarLibro;

        public LibraryFacade (CrearLibro createLibro, GetLibros getLibros, ActualizarLibro actualizarLibro, EliminarLibro eliminarLibro)
        {
            _createLibro = createLibro;
            _getLibro = getLibros;
            _actualizarLibro = actualizarLibro;
            _eliminarLibro = eliminarLibro;
        }

        public async Task CrearLibroAsync (Libro libro)
        {
            await _createLibro.Ejecutar(libro);
        }

        public async Task ActualizarLibroAsync (Libro libro)
        {
            await _actualizarLibro.Ejecutar(libro);
        }
        public async Task EliminarLibroAsync(int id)
        {
            await _eliminarLibro.Ejecutar(id);
        }
        public async Task<IEnumerable<Libro>> GetLibroAllAsync(int? idAutor = null, int? idCategoria = null)
        {
            // Pasamos los filtros al UseCase
            return await _getLibro.Ejecutar(idAutor, idCategoria);
        }

    }
}
