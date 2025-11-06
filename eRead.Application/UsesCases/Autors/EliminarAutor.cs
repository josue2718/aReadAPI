using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.Interfaces;

namespace eRead.Application.UsesCases.Autors
{
   public class EliminarAutor
    {
        private readonly IAutorRepository _repository;

        public EliminarAutor(IAutorRepository repository)
        {
            _repository = repository;
        }

        public async Task Ejecutar(int id)
        {
            await _repository.EliminarAutorAsync(id);
        }
    }
}
