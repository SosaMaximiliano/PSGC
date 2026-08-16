using SistemaGestionComercial.Entidades.Abstract;
using SistemaGestionComercial.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Entidades
{
    public class Servicio : Comercializable
    {
        public EServicioEspecialidad Especialidad { get; private set; }
        public bool RequiereTurno { get; private set; }
        
        public Servicio(
            string nombre, 
            decimal precio, 
            string? descripcion, 
            EServicioEspecialidad especialidad, 
            bool requiereTurno):base(nombre, precio, descripcion)
        {
            Nombre = nombre;
            Precio = precio;
            Descripcion = descripcion;
            Especialidad = especialidad;
            RequiereTurno = requiereTurno;
        }
    }
}
