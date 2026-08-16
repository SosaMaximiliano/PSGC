using SistemaGestionComercial.Entidades.Abstract;
using SistemaGestionComercial.Enums;
using System.Collections;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SistemaGestionComercial.Entidades
{
    public class Membresia : Comercializable
    {
        public EMembresia Tipo { get; private set; }

        public Membresia(
            string nombre,
            EMembresia tipo, 
            decimal precio, 
            string? descripcion): base(nombre, precio, descripcion)
        {
            Tipo = tipo;
            Precio = precio;
            Nombre = nombre;
            Descripcion = descripcion;
        }


    }
}