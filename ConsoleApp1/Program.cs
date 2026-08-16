using SistemaGestionComercial.Entidades;
using SistemaGestionComercial.Entidades.Abstract;
using SistemaGestionComercial.Enums;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*CatalogoProductos c = new();

            Producto pr1 = new(null, "Yerba", 1500, 1000, 0.500, EProductoCategoria.Almacen, null,100);
            Producto pr2 = new(null, "Cafe", 3000, 2000, 0.200, EProductoCategoria.Almacen, null,100);
            Producto pr3 = new(null, "Poet", 1500, 900, 1, EProductoCategoria.Limpieza, null,100);
            Producto pr4 = new(null, "Vino Tinto", 6000, 5000, 0.900, EProductoCategoria.Bebidas, null,100);
            c.AgregarProducto(pr1);
            c.AgregarProducto(pr2);
            c.AgregarProducto(pr3);
            c.AgregarProducto(pr4);


            Carrito carrito = new();
            ItemVenta yerba = new ItemVenta(pr1, 5);
            ItemVenta cafe = new ItemVenta(pr2, 7);
            ItemVenta vino2 = new ItemVenta(pr4, 4);
            ItemVenta poet = new ItemVenta(pr3, 1);
            ItemVenta vino = new ItemVenta(pr4, 2);
            carrito.AgregarProductos(yerba);
            carrito.AgregarProductos(vino2);
            carrito.AgregarProductos(cafe);
            carrito.AgregarProductos(poet);
            carrito.AgregarProductos(vino);
            
            Venta venta = new Venta(null, carrito.Elementos, EFormaDePago.Efectivo);
            Console.WriteLine(venta.ToString());
            c.MostrarCatalogo();*/


            /*
            Carrito carritoServicio = new();

            Servicio servicio = new Servicio("Corte de pelo", 25000, null, EServicioEspecialidad.Servicio1, true);
            ItemVenta itemServicio = new ItemVenta(servicio, 1);
            carritoServicio.AgregarProductos(itemServicio);
            Venta venta2 = new Venta(null, carritoServicio.Elementos, EFormaDePago.Transferencia, 25);
            Console.WriteLine(venta2.ToString());
            */

            Membresia m1 = new("Pase libre", EMembresia.Diaria, 5000, "Venís un solo día.");
            Membresia m2 = new("Pase libre", EMembresia.Mensual, 40000, "Venís todo el mes.");
            Membresia m3 = new("Pase libre", EMembresia.Anual, 450000, "Venís todo el año.");
            
            Cliente c = new("Max", "Payne", 135813, "Barrio las pelotas");
            
            Suscripcion s = new(m1, c);
            SuscripcionRepository suscripciones = new();
            suscripciones.Agregar(s);
            Console.WriteLine(suscripciones.ObtenerPorCliente("4").ToString());
        }
    }
}
