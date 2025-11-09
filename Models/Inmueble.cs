using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Models
{
    public class Inmueble
    {
        [Key]
        public int IdInmueble { get; set; }

        [Required]
        public string Direccion { get; set; }

        public string? Uso { get; set; }

        public string? Tipo { get; set; }

        public int Ambientes { get; set; }

        public decimal Valor { get; set; }

        public bool Disponible { get; set; }

        public string? Imagen { get; set; }

        [ForeignKey(nameof(Propietario))]
        public int IdPropietario { get; set; }
        public Propietario? Propietario { get; set; }

        public ICollection<Contrato>? Contratos { get; set; }
    }
}

