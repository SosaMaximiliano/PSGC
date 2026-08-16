using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Entidades.Abstract
{
    public abstract class Comercializable
    {
        public string Id { get; protected set; }
        public string Nombre { get; protected set; }
        public string? Descripcion { get; protected set; }
        public decimal Precio { get; protected set; }

        protected Comercializable(string nombre, decimal precio, string? descripcion)
        {
            Id = Auxiliar.GenerarId();
            Nombre = nombre;
            Precio = precio;
            Descripcion = descripcion;
        }

        public void CambiarPrecio(decimal nuevoPrecio)
        {
            if (nuevoPrecio < 0)
                throw new ArgumentException("El precio no puede ser menor a cero.");
            this.Precio = nuevoPrecio;
        }

        public void CambiarNombre(string nuevoNombre)
        {
            if (string.IsNullOrWhiteSpace(nuevoNombre))
                throw new ArgumentException("El nombre no puede estar vacío.");

            this.Nombre = nuevoNombre;
        }

        public void CambiarDescripcion(string nuevaDescripcion)
        {
            this.Descripcion = nuevaDescripcion;
        }
    }
}
