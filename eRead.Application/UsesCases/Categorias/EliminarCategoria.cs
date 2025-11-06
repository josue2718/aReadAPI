using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.Interfaces;

namespace eRead.Application.UsesCases.Categorias
{
   public class EliminarCategoria
    {
        private readonly ICategoriaRepository _repository;

        public EliminarCategoria(ICategoriaRepository repository)
        {
            _repository = repository;
        }

        public async Task Ejecutar(int id)
        {
            await _repository.EliminarCategoriaAsync(id);
        }
    }
}
