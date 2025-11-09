using TPLAB3_WebApi_TobaresBlasAlberto.Data;
using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Repositorios
{
    public class RepositorioInmueble : IRepositorioInmueble
    {
        private readonly DataContext _context;

        public RepositorioInmueble(DataContext context)
        {
            _context = context;
        }

        public List<Inmueble> ObtenerPorPropietario(int idPropietario)
        {
            return _context.Inmuebles
                .Where(i => i.IdPropietario == idPropietario)
                .ToList();
        }

        public Inmueble ObtenerPorId(int id)
        {
            return _context.Inmuebles.Find(id);
        }

        public void Alta(Inmueble inmueble)
        {
            _context.Inmuebles.Add(inmueble);
            _context.SaveChanges();
        }

        public void CambiarEstado(int id)
        {
            var inmueble = _context.Inmuebles.Find(id);
            if (inmueble != null)
            {
                inmueble.Disponible = !inmueble.Disponible;
                _context.SaveChanges();
            }
        }
        public void CambiarDisponibilidad(int idInmueble, bool disponible)
{
    var inmueble = _context.Inmuebles.FirstOrDefault(i => i.IdInmueble == idInmueble);
    if (inmueble != null)
    {
        inmueble.Disponible = disponible;
        _context.SaveChanges();
    }
}
    }
}
