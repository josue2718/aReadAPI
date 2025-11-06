using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.Interfaces;

namespace eRead.Application.UsesCases.Libros
{
   public class EliminarLibro
    {
        private readonly ILibroRepository _repository;

        public EliminarLibro(ILibroRepository repository)
        {
            _repository = repository;
        }

        public async Task Ejecutar(int id)
        {
            await _repository.EliminarLibroAsync(id);
        }
    }
}
