using System.ComponentModel.DataAnnotations;

namespace Adopcion.Models
{
    public class Mascota
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Raza { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Especie { get; set; } = string.Empty;
        
        [Required]
        [StringLength(20)]
        public string Tamaño { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string Color { get; set; } = string.Empty;
        
        [Required]
        public bool Vacunas { get; set; }
        
        public int Edad { get; set; }
        
        [StringLength(500)]
        public string? Descripcion { get; set; }
        
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        
        public bool Disponible { get; set; } = true;
    }
}
