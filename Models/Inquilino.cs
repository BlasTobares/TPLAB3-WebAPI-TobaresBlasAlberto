using System.ComponentModel.DataAnnotations;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Models
{
    public class Inquilino
    {
        [Key]
        public int IdInquilino { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Apellido { get; set; }

        [Required]
        public string Dni { get; set; }

        [Required]
        public string Telefono { get; set; }

        [Required]
        public string Email { get; set; }

        public ICollection<Contrato>? Contratos { get; set; }
    }
}

