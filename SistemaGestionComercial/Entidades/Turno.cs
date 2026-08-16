using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Entidades
{
    public class Turno
    {
        public DateTime FechaHora {  get; private set; }
        public TimeSpan? Duracion { get; private set; }
        public Cliente Cliente { get; private set; }
        public string Profesional { get; private set; }
        public string? Descripcion { get; private set; }

        public Turno(DateTime fechaHora, TimeSpan? duracion, Cliente cliente, string profesional, string? descripcion)
        {
            FechaHora = fechaHora;
            Duracion = duracion;
            Cliente = cliente;
            Profesional = profesional;
            Descripcion = descripcion;
        }
    }
}
