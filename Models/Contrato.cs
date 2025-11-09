using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Models
{
    public class Contrato
    {
        [Key]
        public int IdContrato { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public DateTime FechaFinalizacion { get; set; }

        [Required]
        public decimal MontoAlquiler { get; set; }

        public bool Estado { get; set; }

        [ForeignKey(nameof(Inquilino))]
        public int IdInquilino { get; set; }

        public Inquilino? Inquilino { get; set; }

        [ForeignKey(nameof(Inmueble))]
        public int IdInmueble { get; set; }

        public Inmueble? Inmueble { get; set; }

        public ICollection<Pago>? Pagos { get; set; }
    }
}

