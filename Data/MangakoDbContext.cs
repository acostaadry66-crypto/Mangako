using Microsoft.EntityFrameworkCore;
using Mangako.Models;

namespace Mangako.Data
{
    public class MangakoDbContext : DbContext
    {
        public MangakoDbContext(DbContextOptions<MangakoDbContext> options)
            : base(options)
        {
        }

        // DbSets - Tablas de la base de datos
        public DbSet<Publicacion> Publicaciones { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Categoria> Categorias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de relaciones
            modelBuilder.Entity<Comentario>()
                .HasOne(c => c.Publicacion)
                .WithMany(p => p.Comentarios)
                .HasForeignKey(c => c.PublicacionId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación Categoria - Publicacion
            modelBuilder.Entity<Publicacion>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Publicaciones)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Datos iniciales - Categorías
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria
                {
                    Id = 1,
                    Nombre = "Shonen",
                    Descripcion = "Anime y manga orientado a público joven masculino",
                    ColorHex = "#F06292",
                    Icono = "⚔️",
                    Orden = 1
                },
                new Categoria
                {
                    Id = 2,
                    Nombre = "Seinen",
                    Descripcion = "Contenido maduro para adultos",
                    ColorHex = "#3F51B5",
                    Icono = "🎭",
                    Orden = 2
                },
                new Categoria
                {
                    Id = 3,
                    Nombre = "Shojo",
                    Descripcion = "Historias románticas y drama",
                    ColorHex = "#EC407A",
                    Icono = "💕",
                    Orden = 3
                },
                new Categoria
                {
                    Id = 4,
                    Nombre = "Isekai",
                    Descripcion = "Mundos paralelos y fantasía",
                    ColorHex = "#AB47BC",
                    Icono = "🌍",
                    Orden = 4
                },
                new Categoria
                {
                    Id = 5,
                    Nombre = "Slice of Life",
                    Descripcion = "Historias cotidianas y realistas",
                    ColorHex = "#66BB6A",
                    Icono = "☕",
                    Orden = 5
                },
                new Categoria
                {
                    Id = 6,
                    Nombre = "Mecha",
                    Descripcion = "Robots gigantes y batallas",
                    ColorHex = "#78909C",
                    Icono = "🤖",
                    Orden = 6
                },
                new Categoria
                {
                    Id = 7,
                    Nombre = "Deportes",
                    Descripcion = "Competición y superación",
                    ColorHex = "#FF7043",
                    Icono = "⚽",
                    Orden = 7
                },
                new Categoria
                {
                    Id = 8,
                    Nombre = "Terror",
                    Descripcion = "Suspenso y horror",
                    ColorHex = "#424242",
                    Icono = "👻",
                    Orden = 8
                }
            );

            // Datos iniciales - Publicaciones
            modelBuilder.Entity<Publicacion>().HasData(
                new Publicacion
                {
                    Id = 1,
                    Titulo = "Attack on Titan - Final Season",
                    Contenido = "Una obra maestra que cierra con broche de oro. La animación de MAPPA es espectacular y la historia llega a su conclusión épica.",
                    CategoriaId = 1,
                    TipoPublicacion = "Anime",
                    Calificacion = 10,
                    ImagenUrl = "/img/ataque.jpg",
                    AutorNombre = "Brook",
                    EsDestacado = true,
                    FechaCreacion = new DateTime(2024, 11, 6),
                    FechaActualizacion = new DateTime(2024, 11, 6)
                },
                new Publicacion
                {
                    Id = 2,
                    Titulo = "Chainsaw Man - Volumen 14",
                    Contenido = "Fujimoto nunca decepciona. Los giros argumentales siguen siendo impredecibles y la acción está mejor que nunca.",
                    CategoriaId = 2,
                    TipoPublicacion = "Manga",
                    Calificacion = 9,
                    ImagenUrl = "/img/chainsaw.jpg",
                    AutorNombre = "Usuario Demo",
                    EsDestacado = false,
                    FechaCreacion = new DateTime(2024, 11, 9),
                    FechaActualizacion = new DateTime(2024, 11, 9)
                },
                new Publicacion
                {
                    Id = 3,
                    Titulo = "Frieren: Beyond Journey's End",
                    Contenido = "Una historia hermosa sobre el paso del tiempo y la inmortalidad. Animación impecable y banda sonora emotiva.",
                    CategoriaId = 5,
                    TipoPublicacion = "Anime",
                    Calificacion = 10,
                    ImagenUrl = "/img/frieren.jpg",
                    AutorNombre = "Desconocido",
                    EsDestacado = true,
                    FechaCreacion = new DateTime(2024, 11, 10),
                    FechaActualizacion = new DateTime(2024, 11, 10)
                }
            );
        }
    }
}