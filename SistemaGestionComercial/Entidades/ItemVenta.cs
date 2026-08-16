using SistemaGestionComercial.Entidades.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Entidades
{
    /// <summary>
    /// La clase ItemVenta permite que todo producto Comercializable pueda 
    /// formar parte de un carrito de compras.
    /// </summary>

    public class ItemVenta
    {
        public Comercializable Item;
        public long Cantidad;

        public ItemVenta(Comercializable item, long cantidad)
        {
            if (item is null)
                throw new ArgumentNullException();

            Cantidad = cantidad;
            Item = item;
        }

        public override bool Equals(object? obj)
        {
            if (obj is not ItemVenta otro)
                return false;

            if (this.Item.GetType() != otro.Item.GetType())
                return false;

            return Item.Equals(otro.Item);
        }

        public override int GetHashCode()
        { return Item.GetHashCode(); }
    }
}
