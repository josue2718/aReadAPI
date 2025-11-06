using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using eRead.Application.Interfaces;
using eRead.Domain.Entities;

namespace eRead.Application.UsesCases.Autors
{
    public class GetAutor
    {
        private readonly IAutorRepository _repo;
        public GetAutor(IAutorRepository repo)
        {
            _repo = repo;
        }
        public async Task<IEnumerable<Autor>> Ejecutar()
        {
            return await _repo.GetAutorAllAsync();
        }

    }
}
