using SistemaGestionComercial.Entidades;
using SistemaGestionComercial.Enums;

namespace TestSistemaGestionComercial
{
    public class TestProductoRepository
    {
        ProductoRepository catalogo = new ProductoRepository();

        [Fact]
        public void CargarProductosACatalogoCorrectamente()
        {
            //Arrange
            Producto producto = new Producto(null, "Bizcochito", 1500, 1000, 10, EProductoCategoria.Almacen,null);

            //Act
            catalogo.AgregarProducto(producto);

            //Assert
            //Assert.Equal(producto, catalogo.Productos[0]);
            Assert.Contains(producto, catalogo.ObtenerTodosLosProductos());

        }


        [Fact]
        public void ValidarSiProductoExisteEnCatalogo()
        {
            //Arrange
            Producto producto = new Producto(null, "Bizcochito", 1500, 1000, 10, EProductoCategoria.Almacen, null);

            //Act
            catalogo.AgregarProducto(producto);
            bool salida = catalogo.ProductoExiste(producto);

            //Assert
            Assert.True(salida);

        }

        [Fact]
        public void ObtenerProductoPorNombre()
        {
            //Arr
            Producto producto = new Producto(null, "Bizcochito", 1500, 1000, 10, EProductoCategoria.Almacen, null);
            
            //Act
            catalogo.AgregarProducto(producto);
            Producto? prAux = catalogo.ObtenerProducto("Bizcochito");
            //Ass
            Assert.IsType<Producto>(prAux);
        }
    }
}
