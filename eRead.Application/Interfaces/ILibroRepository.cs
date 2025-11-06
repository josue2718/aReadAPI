using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.UseCases.Libros;
using eRead.Domain.Entities;

namespace eRead.Application.Interfaces
{
    public interface ILibroRepository
    {
   
        Task AgregarAsync(Libro libro);
        Task ActualizarLibroAsync (Libro libro);
        Task EliminarLibroAsync (int id);
        IQueryable<Libro> GetLibroAll();


    }
}
