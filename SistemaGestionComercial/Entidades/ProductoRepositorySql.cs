using SistemaGestionComercial.Enums;
using SistemaGestionComercial.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Entidades
{
    public class ProductoRepositorySql : IProductoRepository
    {
        private List<Producto> Productos = new List<Producto>();

        public void MostrarCatalogo() { }

        public void AgregarProducto(Producto producto) { }

        public bool ProductoExiste(Producto producto) { return false; }

        public Producto? ObtenerProducto(string id)
        {
            return Productos.SingleOrDefault(p => p.Id == id);
        }

        public IEnumerable<Producto> ObtenerTodosLosProductos()
        { return new List<Producto>(); }
    }
}
