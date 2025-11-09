using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using System.Collections.Generic;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Repositorios
{
    public interface IRepositorioContrato
    {
        Contrato ObtenerPorInmueble(int idInmueble);
        void Alta(Contrato contrato);
        List<Contrato> ObtenerPorPropietario(int idPropietario);
        bool Finalizar(int id); 
    }
}

