using TPLAB3_WebApi_TobaresBlasAlberto.Data;
using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using Microsoft.EntityFrameworkCore;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Repositorios
{
    public class RepositorioContrato : IRepositorioContrato
    {
        private readonly DataContext _context;

        public RepositorioContrato(DataContext context)
        {
            _context = context;
        }

        public Contrato ObtenerPorInmueble(int idInmueble)
        {
            return _context.Contratos
                .Include(c => c.Inquilino)
                .Include(c => c.Inmueble)
                .ThenInclude(i => i.Propietario)
                .FirstOrDefault(c => c.IdInmueble == idInmueble && c.Estado == true);
        }

        public void Alta(Contrato contrato)
        {
            _context.Contratos.Add(contrato);
            _context.SaveChanges();
        }

        public List<Contrato> ObtenerPorPropietario(int idPropietario)
        {
            return _context.Contratos
                .Include(c => c.Inquilino)
                .Include(c => c.Inmueble)
                .Where(c => c.Inmueble.IdPropietario == idPropietario)
                .ToList();
        }

        public bool Finalizar(int id)
        {
            var contrato = _context.Contratos.Find(id);
            if (contrato != null && contrato.Estado)
            {
                contrato.Estado = false;
                _context.SaveChanges();
                return true;
            }
            return false;
        }
    }
}

