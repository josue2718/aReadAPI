using System.Threading.Tasks;
using eRead.Application.Interfaces;
using eRead.Domain.Entities;

namespace eRead.Application.UseCases.Categorias
{
    public class CrearCategoria
    {
        private readonly ICategoriaRepository _repo;

        public CrearCategoria(ICategoriaRepository repo)
        {
            _repo = repo;
        }

        public async Task Ejecutar(Categoria categoria)
        {
            await _repo.CrearCategoriaAsync(categoria);
        }
    }
}
