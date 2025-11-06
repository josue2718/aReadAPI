using Microsoft.EntityFrameworkCore;
using eRead.Domain.Entities;

namespace eRead.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Libro> Libros { get; set; }
        public DbSet<Autor> Autores { get; set; }
        public DbSet<Categoria> Categorias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar relación Libro -> Autor (muchos libros a un autor)
            modelBuilder.Entity<Libro>()
                .HasOne(l => l.autor)
                .WithMany() // si quieres que Autor tenga colección de libros, reemplaza con .WithMany(a => a.Libros)
                .HasForeignKey(l => l.id_autor)
                .OnDelete(DeleteBehavior.Restrict); // evita borrado en cascada accidental

            // Configurar relación Libro -> Categoria (muchos libros a una categoría)
            modelBuilder.Entity<Libro>()
                .HasOne(l => l.categoria)
                .WithMany() // si quieres que Categoria tenga colección de libros, reemplaza con .WithMany(c => c.Libros)
                .HasForeignKey(l => l.id_categoria)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
