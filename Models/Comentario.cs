using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mangako.Models
{
    public class Comentario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(1000)]
        public string Contenido { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string AutorNombre { get; set; } = "Anónimo";

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // Relación con Publicación
        [Required]
        public int PublicacionId { get; set; }

        [ForeignKey("PublicacionId")]
        public Publicacion? Publicacion { get; set; }

        // Relación con Usuario (puede ser null)
        [StringLength(450)]
        public string? UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]
        public Usuario? Usuario { get; set; }
    }
}