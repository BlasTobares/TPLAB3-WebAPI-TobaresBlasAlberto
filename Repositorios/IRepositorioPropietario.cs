using TPLAB3_WebApi_TobaresBlasAlberto.Models;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Repositorios
{
    public interface IRepositorioPropietario
    {
        Propietario ObtenerPorEmail(string email);
        Propietario ObtenerPorId(int id);
        void Modificar(Propietario propietario);
    }

}
