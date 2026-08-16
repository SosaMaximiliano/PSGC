using SistemaGestionComercial.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Interfaces
{
    public interface IProductoRepository
    {
        public void MostrarCatalogo();

        public void AgregarProducto(Producto producto);

        public bool ProductoExiste(Producto producto);

        public Producto? ObtenerProducto(string id);

        public IEnumerable<Producto> ObtenerTodosLosProductos();
    }
}
