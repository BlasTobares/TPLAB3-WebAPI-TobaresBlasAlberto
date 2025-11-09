using TPLAB3_WebApi_TobaresBlasAlberto.Models;
using System.Collections.Generic;

namespace TPLAB3_WebApi_TobaresBlasAlberto.Repositorios
{
    public interface IRepositorioPago
    {
        void Alta(Pago pago);
        IList<Pago> ObtenerPorContrato(int idContrato);
        Pago ObtenerPorId(int idPago);
        void Actualizar(Pago pago);
    }
}


