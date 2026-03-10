using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaMVC.Models
{
    [Table("libros")]
    public class Libro
    {
        [Key]
        [Column("id_libro")]
        public int IdLibro { get; set; }

        [Column("codigo_libro")]
        public string CodigoLibro { get; set; } = string.Empty;

        [Column("titulo")]
        public string Titulo { get; set; } = string.Empty;

        [Column("anio_publicacion")]
        public int? AnioPublicacion { get; set; }

        [Column("stock")]
        public int Stock { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("registro_fecha")]
        public DateTime RegistroFecha { get; set; }

        [Column("estado")]
        public bool Estado { get; set; }
    }
}