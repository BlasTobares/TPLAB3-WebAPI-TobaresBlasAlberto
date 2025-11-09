using TPLAB3_WebApi_TobaresBlasAlberto.Data;
using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using System.Linq;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Repositorios
{
    public class RepositorioPropietario : IRepositorioPropietario
    {
        private readonly DataContext _context;
        public RepositorioPropietario(DataContext context)
        {
            _context = context;
        }

        public Propietario ObtenerPorEmail(string email)
        {
            return _context.Propietarios.FirstOrDefault(p => p.Email == email);
        }

        public Propietario ObtenerPorId(int id)
        {
            return _context.Propietarios.Find(id);
        }

        public void Modificar(Propietario propietario)
        {
            _context.Propietarios.Update(propietario);
            _context.SaveChanges();
        }
    }
}
