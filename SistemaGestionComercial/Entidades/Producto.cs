using SistemaGestionComercial.Entidades.Abstract;
using SistemaGestionComercial.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Entidades
{
    public class Producto : Comercializable
    {
        public string? Codigo { get; private set; }
        public decimal Costo { get; private set; }
        public long? Stock { get; private set; }
        public double Presentacion { get; private set; }
        public EProductoCategoria Categoria { get; private set; }

        public Producto(
            string? codigo,
            string nombre,
            decimal precio,
            decimal costo,
            double presentacion,
            EProductoCategoria categoria,
            string? descripcion,
            long? stock = 0) : base(nombre, precio, descripcion)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre no puede estar vacío.");

            if (precio < 0)
                throw new ArgumentException("El precio no puede ser menor a cero.");

            if (precio < 0)
                throw new ArgumentException("El costo no puede ser menor a cero.");

            if (stock < 0)
                throw new ArgumentException("La cantidad no puede ser menor a cero.");

            Codigo = codigo;
            Precio = precio;
            Stock = stock;
            Nombre = nombre;
            Costo = costo;
            Categoria = categoria;
            Descripcion = descripcion;
        }

        public void AumentarStock(long cantidad)
        {
            if (cantidad < 0)
                throw new ArgumentException("La cantidad no puede ser menor a cero.");

            this.Stock += cantidad;
        }

        public void DisminuirStock(long cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero.");

            if (this.Stock < cantidad)
                throw new ArgumentException("Stock insuficiente.");

            this.Stock -= cantidad;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Código: {Codigo}, Nombre: {Nombre}, Precio: {Precio}, Costo: {Costo}, Stock: {Stock}";
        }

        public override bool Equals(object? obj)
        {
            if (obj?.GetType() == typeof(Producto))
            {
                Producto producto = (Producto)obj;
                return Categoria == producto.Categoria && Nombre == producto.Nombre && Presentacion == producto.Presentacion;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return (Categoria, Nombre).GetHashCode();
        }


        public void CambiarCosto(decimal nuevoCosto)
        {
            if (nuevoCosto < 0)
                throw new ArgumentException("El nuevo costo no puede ser menor a cero.");
            
            this.Costo = nuevoCosto;
        }


        public void CambiarCategoria(EProductoCategoria nuevaCategoria)
        {
            this.Categoria = nuevaCategoria;
        }
    }
}
