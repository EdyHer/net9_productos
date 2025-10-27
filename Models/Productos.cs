using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ApiEmpresa.Models
{
    [Table("producto")] // <-- cámbialo si tu tabla es "productos"
    public class Productos
    {
        [Key]
        [Column("id_producto")]
        public int id_producto { get; set; }

        [Column("codigo")]
        [StringLength(10)]
        public string? codigo { get; set; }

        [Required]
        [Column("producto")]
        [StringLength(50)]
        public string producto { get; set; } = null!;

        [Column("descripcion")]
        [StringLength(300)]
        public string? descripcion { get; set; }

        [Column("presentacion")]
        [StringLength(50)]
        public string? presentacion { get; set; }

        [Column("precio_costo")]
        [Precision(8, 2)]
        public decimal? precio_costo { get; set; }

        [Required]
        [Column("fecha_vencimiento")]
        public DateTime fecha_vencimiento { get; set; }
    }
}
