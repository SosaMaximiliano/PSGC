using SistemaGestionComercial.Entidades.Abstract;
using SistemaGestionComercial.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Entidades
{
    public class Venta
    {
        public string Id { get; private set; }
        public Cliente? Cliente { get; private set; }
        public List<ItemVenta> Items { get; private set; }
        public DateTime FechaVenta { get; private set; }
        public decimal Subtotal { get; private set; }
        public decimal PrecioFinal { get; private set; }
        public decimal Impuestos { get; private set; }
        public bool EstaPagado { get; private set; }
        public EFormaDePago FormaDePago { get; private set; }


        public Venta(
            Cliente? cliente,
            List<ItemVenta> items,
            EFormaDePago formaDePago,
            decimal impuestos = 0
            )
        {
            Id = Auxiliar.GenerarId();
            Cliente = cliente;
            Items = items;
            FechaVenta = DateTime.Now;
            EstaPagado = true;
            FormaDePago = formaDePago;
            Impuestos = impuestos;

            foreach (ItemVenta e in items)
            {
                Subtotal += e.Item.Precio * e.Cantidad;

                if (e.Item.GetType() == typeof(Producto))
                {
                    Producto p = (Producto)e.Item;
                    p.DisminuirStock(e.Cantidad);
                }
            }

            PrecioFinal = Subtotal + (Subtotal * Impuestos/100);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Id: {Id}");
            if (Cliente != null)
                sb.AppendLine($"Cliente: {Cliente}");
            foreach (ItemVenta item in Items)
                sb.AppendLine($"{item.Item.Nombre}: X {item.Cantidad} | " +
                    $"Unitario: ${item.Item.Precio} | " +
                    $"Total: ${item.Item.Precio * item.Cantidad}");
            if (EstaPagado)
                sb.AppendLine($"Forma de pago: {FormaDePago}".ToString());
            sb.AppendLine($"Impuestos: {Subtotal * Impuestos / 100} ({Impuestos}%)");
            sb.AppendLine($"Total: {PrecioFinal}".ToString());

            return sb.ToString();
        }

    }
}
