using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Models
{
    public class Pago
    {
        [Key]
        public int IdPago { get; set; }

        public DateTime FechaPago { get; set; }

        public decimal Monto { get; set; }

        public string? Detalle { get; set; }

        public bool Estado { get; set; }

        [ForeignKey(nameof(Contrato))]
        public int IdContrato { get; set; }

        public Contrato? Contrato { get; set; }
    }
}

