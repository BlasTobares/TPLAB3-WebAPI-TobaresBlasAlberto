using System.ComponentModel.DataAnnotations;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Models
{
    public class Propietario
    {
        [Key]
        public int IdPropietario { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Apellido { get; set; }

        [Required]
        public string Dni { get; set; }

        public string Telefono { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Clave { get; set; }

        public ICollection<Inmueble>? Inmuebles { get; set; }
    }
}

