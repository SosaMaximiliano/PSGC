using SistemaGestionComercial.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Interfaces
{
    public interface ISuscripcionRepository
    {
        void Agregar(Suscripcion suscripcion);

        Suscripcion? ObtenerPorCliente(int dniCliente);

        IEnumerable<Suscripcion> ObtenerTodas();
    }
}
