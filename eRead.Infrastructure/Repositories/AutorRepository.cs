using System.Threading.Tasks;
using eRead.Domain.Entities;
using eRead.Application.Interfaces;
using eRead.Infrastructure.Persistence;
using eRead.Application.UsesCases.Autors;
using Microsoft.EntityFrameworkCore;


namespace eRead.Infrastructure.Repositories
{
    public class AutorRepository : IAutorRepository
    {
        private readonly AppDbContext _context;

        public AutorRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CrearAutorAsync(Autor autor)
        {
            await _context.Autores.AddAsync(autor); 
            await _context.SaveChangesAsync();
        }
        public async Task EliminarAutorAsync(int id)
        {
            var autor = await _context.Autores.FindAsync(id);
            if (autor != null)
            {
                _context.Autores.Remove(autor);
                await _context.SaveChangesAsync();
            }
        }
        public async Task ActualizarAutorAsync(Autor autor)
        {
            var existing = await _context.Autores.FindAsync(autor.id_autor);
            if (existing != null)
            {
                await _context.SaveChangesAsync();
            }
        }


        public async Task<IEnumerable<Autor>> GetAutorAllAsync()
          => await _context.Autores.ToListAsync();
    }
}
