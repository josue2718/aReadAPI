using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.Interfaces;
using eRead.Domain.Entities;

namespace eRead.Application.UsesCases.Libros
{
    public class ActualizarAutor
    {
        private readonly IAutorRepository _repo;

        public ActualizarAutor(IAutorRepository repo)
        {
            _repo = repo;
        }

        public async Task Ejecutar(Autor autor)
        {
            await _repo.ActualizarAutorAsync(autor);
        }
    }
}
