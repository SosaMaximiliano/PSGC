using SistemaGestionComercial.Entidades;
using SistemaGestionComercial.Enums;

namespace SistemaGestionComercial.Tests.Entidades
{
    public class ProductoTests
    {
        private static Producto CrearProducto(
            string? codigo = "P001",
            string nombre = "Producto de prueba",
            decimal precio = 1000m,
            decimal costo = 500m,
            long stock = 10,
            EProductoCategoria categoria = EProductoCategoria.Otros,
            string? descripcion = "Descripción de prueba")
        {
            return new Producto(
                codigo,
                nombre,
                precio,
                costo,
                stock,
                categoria,
                descripcion);
        }

        [Fact]
        public void Constructor_DatosValidos_CreaProductoCorrectamente()
        {
            // Arrange
            string codigo = "P001";
            string nombre = "Producto";
            decimal precio = 1000m;
            decimal costo = 500m;
            long stock = 10;
            EProductoCategoria categoria = EProductoCategoria.Otros;
            string descripcion = "Descripción";

            // Act
            Producto producto = new Producto(
                codigo,
                nombre,
                precio,
                costo,
                stock,
                categoria,
                descripcion);

            // Assert
            Assert.NotNull(producto);
            Assert.False(string.IsNullOrWhiteSpace(producto.Id));
            Assert.Equal(codigo, producto.Codigo);
            Assert.Equal(nombre, producto.Nombre);
            Assert.Equal(precio, producto.Precio);
            Assert.Equal(costo, producto.Costo);
            Assert.Equal(stock, producto.Stock);
            Assert.Equal(categoria, producto.Categoria);
            Assert.Equal(descripcion, producto.Descripcion);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void Constructor_NombreVacio_LanzaArgumentException(string nombre)
        {
            // Act & Assert
            Assert.Throws<ArgumentException>(() =>
                CrearProducto(nombre: nombre));
        }

        [Fact]
        public void Constructor_PrecioNegativo_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                CrearProducto(precio: -1m));
        }

        [Fact]
        public void Constructor_StockNegativo_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                CrearProducto(stock: -1));
        }

        [Fact]
        public void Constructor_PrecioCero_CreaProductoCorrectamente()
        {
            Producto producto = CrearProducto(precio: 0m);

            Assert.Equal(0m, producto.Precio);
        }

        [Fact]
        public void Constructor_StockCero_CreaProductoCorrectamente()
        {
            Producto producto = CrearProducto(stock: 0);

            Assert.Equal(0, producto.Stock);
        }

        [Fact]
        public void AumentarStock_CantidadValida_AumentaStock()
        {
            // Arrange
            Producto producto = CrearProducto(stock: 10);

            // Act
            producto.AumentarStock(5);

            // Assert
            Assert.Equal(15, producto.Stock);
        }

        [Fact]
        public void AumentarStock_Cero_NoModificaStock()
        {
            Producto producto = CrearProducto(stock: 10);

            producto.AumentarStock(0);

            Assert.Equal(10, producto.Stock);
        }

        [Fact]
        public void AumentarStock_CantidadNegativa_LanzaArgumentException()
        {
            Producto producto = CrearProducto(stock: 10);

            Assert.Throws<ArgumentException>(() =>
                producto.AumentarStock(-1));

            Assert.Equal(10, producto.Stock);
        }

        [Fact]
        public void DisminuirStock_CantidadValida_DisminuyeStock()
        {
            // Arrange
            Producto producto = CrearProducto(stock: 10);

            // Act
            producto.DisminuirStock(4);

            // Assert
            Assert.Equal(6, producto.Stock);
        }

        [Fact]
        public void DisminuirStock_CantidadIgualAlStock_DejaStockEnCero()
        {
            Producto producto = CrearProducto(stock: 10);

            producto.DisminuirStock(10);

            Assert.Equal(0, producto.Stock);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void DisminuirStock_CantidadCeroONegativa_LanzaArgumentException(
            long cantidad)
        {
            Producto producto = CrearProducto(stock: 10);

            Assert.Throws<ArgumentException>(() =>
                producto.DisminuirStock(cantidad));

            Assert.Equal(10, producto.Stock);
        }

        [Fact]
        public void DisminuirStock_CantidadMayorAlStock_LanzaArgumentException()
        {
            Producto producto = CrearProducto(stock: 10);

            Assert.Throws<ArgumentException>(() =>
                producto.DisminuirStock(11));

            Assert.Equal(10, producto.Stock);
        }

        [Fact]
        public void CambiarPrecio_PrecioValido_CambiaPrecio()
        {
            Producto producto = CrearProducto(
                precio: 1000m,
                costo: 500m);

            producto.CambiarPrecio(1500m);

            Assert.Equal(1500m, producto.Precio);
        }

        [Fact]
        public void CambiarPrecio_PrecioIgualAlCosto_CambiaPrecio()
        {
            Producto producto = CrearProducto(
                precio: 1000m,
                costo: 500m);

            producto.CambiarPrecio(500m);

            Assert.Equal(500m, producto.Precio);
        }

        [Fact]
        public void CambiarPrecio_PrecioMenorAlCosto_LanzaArgumentException()
        {
            Producto producto = CrearProducto(
                precio: 1000m,
                costo: 500m);

            Assert.Throws<ArgumentException>(() =>
                producto.CambiarPrecio(499m));

            Assert.Equal(1000m, producto.Precio);
        }

        [Fact]
        public void CambiarCosto_CostoValido_CambiaCosto()
        {
            Producto producto = CrearProducto(costo: 500m);

            producto.CambiarCosto(700m);

            Assert.Equal(700m, producto.Costo);
        }

        [Fact]
        public void CambiarCosto_CostoCero_CambiaCosto()
        {
            Producto producto = CrearProducto(costo: 500m);

            producto.CambiarCosto(0m);

            Assert.Equal(0m, producto.Costo);
        }

        [Fact]
        public void CambiarCosto_CostoNegativo_LanzaArgumentException()
        {
            Producto producto = CrearProducto(costo: 500m);

            Assert.Throws<ArgumentException>(() =>
                producto.CambiarCosto(-1m));

            Assert.Equal(500m, producto.Costo);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void CambiarNombre_NombreVacio_LanzaArgumentException(
            string nombre)
        {
            Producto producto = CrearProducto(nombre: "Producto original");

            Assert.Throws<ArgumentException>(() =>
                producto.CambiarNombre(nombre));

            Assert.Equal("Producto original", producto.Nombre);
        }

        [Fact]
        public void CambiarNombre_NombreValido_CambiaNombre()
        {
            Producto producto = CrearProducto(nombre: "Producto original");

            producto.CambiarNombre("Producto nuevo");

            Assert.Equal("Producto nuevo", producto.Nombre);
        }

        [Fact]
        public void CambiarDescripcion_DescripcionValida_CambiaDescripcion()
        {
            Producto producto = CrearProducto(
                nombre: "Producto",
                descripcion: "Descripción original");

            producto.CambiarDescripcion("Descripción nueva");

            Assert.Equal("Descripción nueva", producto.Descripcion);
        }

        [Fact]
        public void CambiarCategoria_CategoriaValida_CambiaCategoria()
        {
            Producto producto = CrearProducto(
                categoria: EProductoCategoria.Otros);

            producto.CambiarCategoria(EProductoCategoria.Otros);

            Assert.Equal(EProductoCategoria.Otros, producto.Categoria);
        }

        [Fact]
        public void Equals_MismaCategoriaYMismoNombre_RetornaTrue()
        {
            Producto producto1 = CrearProducto(
                nombre: "Coca Cola",
                categoria: EProductoCategoria.Otros);

            Producto producto2 = CrearProducto(
                nombre: "Coca Cola",
                categoria: EProductoCategoria.Otros);

            Assert.True(producto1.Equals(producto2));
        }

        [Fact]
        public void Equals_DistintoNombre_RetornaFalse()
        {
            Producto producto1 = CrearProducto(nombre: "Producto A");
            Producto producto2 = CrearProducto(nombre: "Producto B");

            Assert.False(producto1.Equals(producto2));
        }

        [Fact]
        public void Equals_MismaCategoriaPeroDistintoNombre_RetornaFalse()
        {
            Producto producto1 = CrearProducto(nombre: "Producto A");
            Producto producto2 = CrearProducto(nombre: "Producto B");

            Assert.False(producto1.Equals(producto2));
        }

        [Fact]
        public void Equals_ObjetoNull_LanzaArgumentNullException()
        {
            Producto producto = CrearProducto();

            Assert.False(producto.Equals(null));
        }

        [Fact]
        public void GetHashCode_MismosDatosGeneraMismoHash()
        {
            Producto producto1 = CrearProducto(
                nombre: "Producto",
                categoria: EProductoCategoria.Otros);

            Producto producto2 = CrearProducto(
                nombre: "Producto",
                categoria: EProductoCategoria.Otros);

            Assert.Equal(
                producto1.GetHashCode(),
                producto2.GetHashCode());
        }

        [Fact]
        public void ToString_ProductoValido_ContieneDatosPrincipales()
        {
            Producto producto = CrearProducto(
                codigo: "P001",
                nombre: "Producto",
                precio: 1000m,
                costo: 500m,
                stock: 10);

            string resultado = producto.ToString();

            Assert.Contains(producto.Id, resultado);
            Assert.Contains("P001", resultado);
            Assert.Contains("Producto", resultado);
            Assert.Contains("1000", resultado);
            Assert.Contains("500", resultado);
            Assert.Contains("10", resultado);
        }
    }
}