using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using System.Collections.Generic;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Repositorios
{
    public interface IRepositorioInmueble
    {
        List<Inmueble> ObtenerPorPropietario(int idPropietario);
        Inmueble ObtenerPorId(int id);
        void Alta(Inmueble inmueble);
        void CambiarEstado(int id);
        void CambiarDisponibilidad(int idInmueble, bool disponible);
    }
}
