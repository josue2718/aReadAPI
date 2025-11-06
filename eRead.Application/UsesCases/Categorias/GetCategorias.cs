using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.Interfaces;
using eRead.Domain.Entities;

namespace eRead.Application.UsesCases.Categorias
{
    public class GetCategoria
    {
        private readonly ICategoriaRepository _repo;
        public GetCategoria(ICategoriaRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<Categoria>> Ejecutar()
        {
            return await _repo.GetCategoriaAllAsync();
        }

    }
}
