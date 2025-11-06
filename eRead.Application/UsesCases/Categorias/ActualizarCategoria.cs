using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.Interfaces;
using eRead.Domain.Entities;

namespace eRead.Application.UsesCases.Libros
{
    public class ActualizarCategoria
    {
        private readonly ICategoriaRepository _repo;

        public ActualizarCategoria(ICategoriaRepository repo)
        {
            _repo = repo;
        }

        public async Task Ejecutar(Categoria categoria)
        {
            await _repo.ActualizarCategoriaAsync(categoria);
        }
    }
}
