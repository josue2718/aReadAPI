using System.Threading.Tasks;
using eRead.Domain.Entities;
using eRead.Application.Interfaces;
using eRead.Infrastructure.Persistence;
using eRead.Application.UsesCases.Libros;
using Microsoft.EntityFrameworkCore;


namespace eRead.Infrastructure.Repositories
{
    public class LibroRepository : ILibroRepository
    {
        private readonly AppDbContext _context;

        public LibroRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AgregarAsync(Libro libro)
        {
            if (libro.id_autor != 0)
            {
                var autorExistente = await _context.Autores.FindAsync(libro.id_autor);
                if (autorExistente != null)
                {
                    // Usar solo la FK
                    libro.autor = null;
                }
                else if (libro.autor != null)
                {
                    // Crear un nuevo autor si no existe
                    await _context.Autores.AddAsync(libro.autor);
                    await _context.SaveChangesAsync();
                    libro.id_autor = libro.autor.id_autor;
                    libro.autor = null; // para evitar doble insert
                }
            }
            else if (libro.autor != null)
            {
                // Crear un nuevo autor si no se pasó id
                await _context.Autores.AddAsync(libro.autor);
                await _context.SaveChangesAsync();
                libro.id_autor = libro.autor.id_autor;
                libro.autor = null;
            }

            // Categoría (igual que Autor)
            if (libro.id_categoria != 0)
            {
                var categoriaExistente = await _context.Categorias.FindAsync(libro.id_categoria);
                if (categoriaExistente != null)
                {
                    libro.categoria = null;
                }
                else if (libro.categoria != null)
                {
                    await _context.Categorias.AddAsync(libro.categoria);
                    await _context.SaveChangesAsync();
                    libro.id_categoria = libro.categoria.id_categoria;
                    libro.categoria = null;
                }
            }
            else if (libro.categoria != null)
            {
                await _context.Categorias.AddAsync(libro.categoria);
                await _context.SaveChangesAsync();
                libro.id_categoria = libro.categoria.id_categoria;
                libro.categoria = null;
            }

            // Finalmente agregar el libro
            await _context.Libros.AddAsync(libro);
            await _context.SaveChangesAsync();
        }
        public async Task EliminarLibroAsync(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro != null)
            {
                _context.Libros.Remove(libro);
                await _context.SaveChangesAsync();
            }
        }
        public async Task ActualizarLibroAsync(Libro libro)
        {
            var existing = await _context.Libros.FindAsync(libro.id_libro);
            if (existing != null)
            {
                await _context.SaveChangesAsync();
            }
        }


        public IQueryable<Libro> GetLibroAll()
        {
            return _context.Libros.AsQueryable();
        }

    }
}
