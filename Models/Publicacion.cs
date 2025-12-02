using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mangako.Models
{
    public class Publicacion
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio")]
        [StringLength(200, ErrorMessage = "El título no puede exceder 200 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El contenido es obligatorio")]
        [StringLength(5000, ErrorMessage = "El contenido no puede exceder 5000 caracteres")]
        public string Contenido { get; set; } = string.Empty;

        [StringLength(20)]
        public string TipoPublicacion { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "La calificación debe estar entre 1 y 10")]
        public int Calificacion { get; set; } = 5;

        [Url(ErrorMessage = "Debe ser una URL válida")]
        [StringLength(500)]
        public string? ImagenUrl { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public DateTime FechaActualizacion { get; set; } = DateTime.Now;

        [Required]
        [StringLength(100)]
        public string AutorNombre { get; set; } = "Anónimo";

        public bool EsDestacado { get; set; } = false;
        public int Vistas { get; set; } = 0;

        // Relación con Categoría
        [Required]
        public int CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]
        public Categoria? Categoria { get; set; }

        // Relación con Comentarios
        public ICollection<Comentario> Comentarios { get; set; } = new List<Comentario>();
    }
}