using TPLAB3_WebApi_TobaresBlasAlberto.Data;
using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using System.Collections.Generic;
using System.Linq;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Repositorios
{
    public class RepositorioInquilino : IRepositorioInquilino
    {
        private readonly DataContext _context;

        public RepositorioInquilino(DataContext context)
        {
            _context = context;
        }

        public void Alta(Inquilino inquilino)
        {
            _context.Inquilinos.Add(inquilino);
            _context.SaveChanges();
        }

        public List<Inquilino> ObtenerTodos()
        {
            return _context.Inquilinos.ToList();
        }

        public Inquilino ObtenerPorId(int id)
        {
            return _context.Inquilinos.FirstOrDefault(x => x.IdInquilino == id);
        }
    }
}
