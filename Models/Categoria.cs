using System.ComponentModel.DataAnnotations;

namespace Mangako.Models
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Descripcion { get; set; }

        [StringLength(20)]
        public string? ColorHex { get; set; } // Para badges de colores

        [StringLength(50)]
        public string? Icono { get; set; } // Emoji o clase de icono

        public bool EsActiva { get; set; } = true;

        public int Orden { get; set; } = 0; // Para ordenar en el menú

        // Relación con Publicaciones
        public ICollection<Publicacion> Publicaciones { get; set; } = new List<Publicacion>();
    }
}
