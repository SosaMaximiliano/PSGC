using System;
using System.Collections.Generic;
using System.Text;
using SistemaGestionComercial.Enums;
using SistemaGestionComercial.Interfaces;

namespace SistemaGestionComercial.Entidades
{
    public class SuscripcionRepository : ISuscripcionRepository
    {
        private readonly List<Suscripcion> Suscripciones;

        public SuscripcionRepository()
        {
            Suscripciones = new List<Suscripcion>();
        }


        public void Agregar(Suscripcion suscripcion)
        {
            Suscripciones.Add(suscripcion);
        }

        /// <summary>
        /// Devuelve una suscripcion de la lista por dni cliente
        /// </summary>
        public Suscripcion? ObtenerPorCliente(int dniCliente)
        {
            foreach (Suscripcion suscr in this.Suscripciones)
            {
                if (suscr != null)
                {
                    if (suscr.Cliente.Dni == dniCliente)
                        return suscr;
                }
            }
            return null;
        }

        public Suscripcion? ObtenerPorCliente(string idCliente)
        {
            return Suscripciones.SingleOrDefault(s => s.IdCliente == idCliente);
        }

        public IEnumerable<Suscripcion> ObtenerTodas()
        { return Suscripciones.AsReadOnly(); }

        public IEnumerable<Suscripcion> ObtenerTodasPorCliente(string idCliente)
        { return Suscripciones.AsReadOnly(); }

        public IEnumerable<Suscripcion> ObtenerTodasPorCliente(int dniCliente)
        { return Suscripciones.AsReadOnly(); }


        public IEnumerable<Suscripcion> ObtenerTodasPorMembresia(string idMembresia)
        { return Suscripciones.AsReadOnly(); }
        
        public IEnumerable<Suscripcion> ObtenerTodasMembresia(EMembresia tipo)
        { return Suscripciones.AsReadOnly(); }
    }
}
