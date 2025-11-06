using eRead.Infrastructure.Persistence;
using eRead.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using eRead.Application.Interfaces;
using eRead.Application.UseCases.Libros;
using eRead.Application.Facades;
using eRead.Application.UsesCases.Libros;
using eRead.Application.UsesCases.Autors;
using eRead.Application.UseCases.Autors;
using eRead.Application.UseCases.Categorias;
using eRead.Application.UsesCases.Categorias;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Cadena de conexión a PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("PostgresConnection");

// 🔹 Registrar DbContext con Npgsql
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// 🔹 Registrar repositorios y casos de uso

// Libros
builder.Services.AddScoped<ILibroRepository, LibroRepository>();
builder.Services.AddScoped<CrearLibro>();
builder.Services.AddScoped<LibraryFacade>();
builder.Services.AddScoped<GetLibros>();
builder.Services.AddScoped<ActualizarLibro>();
builder.Services.AddScoped<EliminarLibro>();

// Autores
builder.Services.AddScoped<IAutorRepository, AutorRepository>();
builder.Services.AddScoped<CrearAutor>();
builder.Services.AddScoped<AutorFacade>();
builder.Services.AddScoped<GetAutor>();
builder.Services.AddScoped<ActualizarAutor>();
builder.Services.AddScoped<EliminarAutor>();

// Categorías
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<CrearCategoria>();
builder.Services.AddScoped<CategoriaFacade>();
builder.Services.AddScoped<GetCategoria>();
builder.Services.AddScoped<ActualizarCategoria>();
builder.Services.AddScoped<EliminarCategoria>();

// 🔹 Agregar controladores y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔹 Configurar CORS (para evitar errores 405 OPTIONS)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()   // Permitir cualquier origen (puedes restringirlo más abajo)
            .AllowAnyHeader()
            .AllowAnyMethod();  // Permite GET, POST, PUT, DELETE, OPTIONS, etc.
    });
});

var app = builder.Build();

// 🔹 Configurar middlewares
app.UseSwagger();
app.UseSwaggerUI();

// 🔹 Habilitar CORS ANTES de MapControllers
app.UseCors("AllowAll");

// 🔹 Habilitar HTTPS redirection (opcional)
app.UseHttpsRedirection();

// 🔹 Habilitar autorización si la usas
app.UseAuthorization();

// 🔹 Mapear controladores
app.MapControllers();

// 🔹 Ejecutar la aplicación
app.Run();
