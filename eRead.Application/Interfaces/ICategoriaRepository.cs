using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.UseCases.Categorias;
using eRead.Domain.Entities;

namespace eRead.Application.Interfaces
{
    public interface ICategoriaRepository
    {

        Task CrearCategoriaAsync(Categoria categoria);
        Task ActualizarCategoriaAsync(Categoria categoria);
        Task EliminarCategoriaAsync(int id);
        Task<IEnumerable<Categoria>> GetCategoriaAllAsync();

    }
}
