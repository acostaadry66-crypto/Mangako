using Mangako.Data;
using Mangako.Models;
using Microsoft.EntityFrameworkCore;

namespace Mangako.Services
{
    public class CategoriaService
    {
        private readonly MangakoDbContext _context;

        public CategoriaService(MangakoDbContext context)
        {
            _context = context;
        }

        public async Task<List<Categoria>> ObtenerTodasAsync()
        {
            return await _context.Categorias
                .Where(c => c.EsActiva)
                .OrderBy(c => c.Orden)
                .ToListAsync();
        }

        public async Task<Categoria?> ObtenerPorIdAsync(int id)
        {
            return await _context.Categorias.FindAsync(id);
        }

        public async Task<Categoria?> ObtenerConPublicacionesAsync(int id)
        {
            return await _context.Categorias
                .Include(c => c.Publicaciones)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
    }
}
