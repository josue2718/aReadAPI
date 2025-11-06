using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.Interfaces;
using eRead.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace eRead.Application.UsesCases.Libros
{
    public class GetLibros
    {
        private readonly ILibroRepository _repo;
        public GetLibros(ILibroRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<Libro>> Ejecutar(int? idAutor = null, int? idCategoria = null)
        {
            // IQueryable para aplicar filtros y joins en la DB
            IQueryable<Libro> query = _repo.GetLibroAll();

            // Incluir relaciones
            query = query.Include(l => l.autor)
                         .Include(l => l.categoria);

            // Aplicar filtros opcionales
            if (idAutor.HasValue)
                query = query.Where(l => l.id_autor == idAutor.Value);

            if (idCategoria.HasValue)
                query = query.Where(l => l.id_categoria == idCategoria.Value);

            // Ejecutar consulta y devolver resultado
            return await query.ToListAsync();
        }


    }
}
