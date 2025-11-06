using System.Threading.Tasks;
using eRead.Domain.Entities;
using eRead.Application.Interfaces;
using eRead.Infrastructure.Persistence;
using eRead.Application.UsesCases.Categorias;
using Microsoft.EntityFrameworkCore;


namespace eRead.Infrastructure.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly AppDbContext _context;

        public CategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CrearCategoriaAsync(Categoria categoria)
        {
            await _context.Categorias.AddAsync(categoria);
            await _context.SaveChangesAsync();
        }
        public async Task EliminarCategoriaAsync(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);
            if (categoria != null)
            {
                _context.Categorias.Remove(categoria);
                await _context.SaveChangesAsync();
            }
        }
        public async Task ActualizarCategoriaAsync(Categoria categoria)
        {
            var existing = await _context.Categorias.FindAsync(categoria.id_categoria);
            if (existing != null)
            {
                await _context.SaveChangesAsync();
            }
        }


        public async Task<IEnumerable<Categoria>> GetCategoriaAllAsync()
          => await _context.Categorias.ToListAsync();
    }
}
