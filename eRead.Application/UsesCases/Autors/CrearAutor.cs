using System.Threading.Tasks;
using eRead.Application.Interfaces;
using eRead.Domain.Entities;

namespace eRead.Application.UseCases.Autors
{
    public class CrearAutor
    {
        private readonly IAutorRepository _repo;

        public CrearAutor(IAutorRepository repo)
        {
            _repo = repo;
        }

        public async Task Ejecutar(Autor autor)
        {
            await _repo.CrearAutorAsync(autor);
        }
    }
}
