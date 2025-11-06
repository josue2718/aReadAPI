using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.UseCases.Autors;
using eRead.Domain.Entities;

namespace eRead.Application.Interfaces
{
    public interface IAutorRepository
    {
   
        Task CrearAutorAsync(Autor autor);
        Task ActualizarAutorAsync (Autor autor);
        Task EliminarAutorAsync (int id);
        Task <IEnumerable<Autor>> GetAutorAllAsync();

    }
}
