using SistemaGestionComercial.Entidades;
using SistemaGestionComercial.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;
using System.Text;

namespace SistemaGestionComercial.Entidades
{
    public class ProductoRepository : IProductoRepository
    {
        private List<Producto> CatalogoProductos { get; set; }

        public ProductoRepository()
        {
            CatalogoProductos = new List<Producto>();
        }

        public void MostrarCatalogo()
        {
            foreach (var item in CatalogoProductos)
                Console.WriteLine(item.ToString());
        }

        public void AgregarProducto(Producto producto)
        {
            if (ProductoExiste(producto))
                throw new ValidationException($"El producto {producto.ToString()} ya se encuentra en el catálogo:");

            CatalogoProductos.Add(producto);
        }

        public bool ProductoExiste(Producto producto)
        {
            return CatalogoProductos.Any(p => p.Equals(producto));
        }


        public Producto? ObtenerProducto(string id)
        {
            return CatalogoProductos.SingleOrDefault(p => p.Id == id);
        }

        public IEnumerable<Producto> ObtenerTodosLosProductos()
        {
            return CatalogoProductos;
        }

    }
}
