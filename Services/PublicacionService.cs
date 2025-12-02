using Mangako.Data;
using Mangako.Models;
using Microsoft.EntityFrameworkCore;

namespace Mangako.Services
{
    public class PublicacionService
    {
        private readonly MangakoDbContext _context;

        public PublicacionService(MangakoDbContext context)
        {
            _context = context;
        }

        // ===== CREATE =====
        public async Task<Publicacion> CrearPublicacionAsync(Publicacion publicacion)
        {
            publicacion.FechaCreacion = DateTime.Now;
            publicacion.FechaActualizacion = DateTime.Now;

            _context.Publicaciones.Add(publicacion);
            await _context.SaveChangesAsync();
            return publicacion;
        }

        // ===== READ =====
        public async Task<List<Publicacion>> ObtenerTodasAsync()
        {
            return await _context.Publicaciones
                .Include(p => p.Categoria)
                .Include(p => p.Comentarios)
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }

        public async Task<List<Publicacion>> ObtenerDestacadasAsync()
        {
            return await _context.Publicaciones
                .Include(p => p.Categoria)
                .Where(p => p.EsDestacado)
                .OrderByDescending(p => p.FechaCreacion)
                .Take(6)
                .ToListAsync();
        }

        public async Task<Publicacion?> ObtenerPorIdAsync(int id)
        {
            return await _context.Publicaciones
                .Include(p => p.Categoria)
                .Include(p => p.Comentarios)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Publicacion>> BuscarPorTituloAsync(string termino)
        {
            return await _context.Publicaciones
                .Include(p => p.Categoria)
                .Where(p => p.Titulo.Contains(termino))
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }

        public async Task<List<Publicacion>> ObtenerPorCategoriaAsync(int categoriaId)
        {
            return await _context.Publicaciones
                .Include(p => p.Categoria)
                .Where(p => p.CategoriaId == categoriaId)
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }

        public async Task<List<Publicacion>> ObtenerPorTipoAsync(string tipo)
        {
            return await _context.Publicaciones
                .Include(p => p.Categoria)
                .Where(p => p.TipoPublicacion == tipo)
                .OrderByDescending(p => p.FechaCreacion)
                .ToListAsync();
        }

        // ===== UPDATE =====
        public async Task<bool> ActualizarPublicacionAsync(Publicacion publicacion)
        {
            try
            {
                publicacion.FechaActualizacion = DateTime.Now;
                _context.Publicaciones.Update(publicacion);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task IncrementarVistasAsync(int id)
        {
            var publicacion = await _context.Publicaciones.FindAsync(id);
            if (publicacion != null)
            {
                publicacion.Vistas++;
                await _context.SaveChangesAsync();
            }
        }

        // ===== DELETE =====
        public async Task<bool> EliminarPublicacionAsync(int id)
        {
            try
            {
                var publicacion = await _context.Publicaciones.FindAsync(id);
                if (publicacion == null) return false;

                _context.Publicaciones.Remove(publicacion);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ===== ESTADÍSTICAS =====
        public async Task<int> ContarTotalPublicacionesAsync()
        {
            return await _context.Publicaciones.CountAsync();
        }

        public async Task<double> ObtenerPromedioCalificacionAsync()
        {
            if (!await _context.Publicaciones.AnyAsync())
                return 0;

            return await _context.Publicaciones.AverageAsync(p => p.Calificacion);
        }
    }
}