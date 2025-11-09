using Microsoft.EntityFrameworkCore;
using TPLAB3_WebApi_TobaresBlasAlberto.Data;
using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using System.Collections.Generic;
using System.Linq;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Repositorios
{
    public class RepositorioPago : IRepositorioPago
    {
        private readonly DataContext _context;

        public RepositorioPago(DataContext context)
        {
            _context = context;
        }

        public void Alta(Pago pago)
        {
            _context.Pagos.Add(pago);
            _context.SaveChanges();
        }

        public IList<Pago> ObtenerPorContrato(int idContrato)
        {
            return _context.Pagos
                .Include(p => p.Contrato)
                .ThenInclude(c => c.Inquilino)
                .Where(p => p.IdContrato == idContrato)
                .ToList();
        }

        public Pago ObtenerPorId(int idPago)
        {
            return _context.Pagos.FirstOrDefault(p => p.IdPago == idPago);
        }

        public void Actualizar(Pago pago)
        {
            _context.Pagos.Update(pago);
            _context.SaveChanges();
        }
    }
}

