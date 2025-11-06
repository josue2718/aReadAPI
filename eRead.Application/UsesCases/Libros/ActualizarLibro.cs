using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.Interfaces;
using eRead.Domain.Entities;

namespace eRead.Application.UsesCases.Libros
{
    public class ActualizarLibro
    {
        private readonly ILibroRepository _repo;

        public ActualizarLibro(ILibroRepository repo)
        {
            _repo = repo;
        }

        public async Task Ejecutar(Libro libro)
        {
            await _repo.ActualizarLibroAsync(libro);
        }
    }
}
