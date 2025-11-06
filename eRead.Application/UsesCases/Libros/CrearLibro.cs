using System.Threading.Tasks;
using eRead.Application.Interfaces;
using eRead.Domain.Entities;

namespace eRead.Application.UseCases.Libros
{
    public class CrearLibro
    {
        private readonly ILibroRepository _repo;

        public CrearLibro(ILibroRepository repo)
        {
            _repo = repo;
        }

        public async Task Ejecutar(Libro libro)
        {
            await _repo.AgregarAsync(libro);
        }
    }
}
