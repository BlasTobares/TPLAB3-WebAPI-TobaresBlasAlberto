using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using System.Collections.Generic;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Repositorios
{
    public interface IRepositorioInquilino
    {
        void Alta(Inquilino inquilino);
        List<Inquilino> ObtenerTodos();
        Inquilino ObtenerPorId(int id);
    }
}
