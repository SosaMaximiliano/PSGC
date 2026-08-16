using SistemaGestionComercial.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Entidades
{
    public class Suscripcion
    {
        public string Id { get; private set; }
        public string IdCliente { get; private set; }
        public string IdMembresia { get; private set; }
        public DateTime FechaAlta { get; private set; }
        public DateTime FechaVencimiento { get; private set; }
        public Membresia Membresia { get; private set; }
        public Cliente Cliente { get; private set; }
        public ESuscripcionEstado Estado { get; private set; }

        public Suscripcion(Membresia membresia, Cliente cliente)
        {
            Id = Auxiliar.GenerarId();
            FechaAlta = DateTime.Now;
            Membresia = membresia;
            Cliente = cliente;
            IdCliente = cliente.Id;
            IdMembresia = membresia.Id;
            switch (membresia.Tipo)
            {
                case EMembresia.Diaria:
                    FechaVencimiento = FechaAlta.AddDays(1);
                    break;
                case EMembresia.Mensual:
                    FechaVencimiento = FechaAlta.AddDays(30);
                    break;
                case EMembresia.Anual:
                    FechaVencimiento = FechaAlta.AddDays(365);
                    break;
                case EMembresia.Otro:
                    break;
            }

            Estado = ESuscripcionEstado.Activa;
        }


        /// <summary>
        /// Revisa el estado de la suscripcion y establece Vencida si se venció
        /// </summary>
        public void VerificarSuscripcion()
        {
            if (FechaVencimiento < DateTime.Today)
                Estado = ESuscripcionEstado.Vencida;
        }


        /// <summary>
        /// Pone el estado de la suscripcion en Suspendida
        /// </summary>
        public void SuspenderSuscripcion()
        {
            Estado = ESuscripcionEstado.Suspendida;
        }


        /// <summary>
        /// Pone el estado de la suscripcion en Activa
        /// </summary>
        public void ActivarSuscripcion()
        {
            Estado = ESuscripcionEstado.Activa;
        }

        public override string ToString()
        {
            VerificarSuscripcion();
            StringBuilder sb = new();
            sb.AppendLine($"ID: {Id}");
            sb.AppendLine($"ID Membresia: {IdMembresia}");
            sb.AppendLine($"ID Cliente: {IdCliente}");
            sb.AppendLine($"Tipo membresía: {Membresia.Tipo}.");
            sb.AppendLine($"Fecha alta: {FechaAlta}");
            sb.AppendLine($"Vencimiento: {FechaVencimiento}");
            sb.AppendLine($"Cliente: {Cliente.Nombre} {Cliente.Apellido}");
            sb.AppendLine($"Estado: {Estado}");
            return sb.ToString();
        }

    }

}
