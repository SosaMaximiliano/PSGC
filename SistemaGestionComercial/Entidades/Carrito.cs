using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Entidades
{
    /// <summary>
    /// La clase Carrito maneja la lista de ItemVenta y permite agregar productos 
    /// siempre que haya stock disponible.
    /// </summary>
    public class Carrito
    {
        private List<ItemVenta> Elementos { get; set; }

        public Carrito()
        {
            Elementos = new List<ItemVenta>();
        }

        public void AgregarItem(ItemVenta item)
        {
            //Si el item ya está en el carrito se analiza el tipo
            int i = ItemExiste(item);
            if (i != -1)
            {
                //Si es Producto, y la suma de todas las apariciones no supera el
                //stock disponible, le sumo la cantidad
                if (item.Item is Producto p)
                {
                    long cantidadTotal = Elementos[i].Cantidad + item.Cantidad;

                    if (p.Stock < cantidadTotal)
                        throw new ArgumentException($"La cantidad de {p.Nombre} " +
                            $"supera el stock disponible: {p.Stock}");
                }

                Elementos[i].Cantidad += item.Cantidad;
                return;
            }

            //Si no existe, es Producto y no supera el stock, se agrega
            if (item.Item is Producto pr)
                if (pr.Stock < item.Cantidad)
                    throw new ArgumentException($"La cantidad de {pr.Nombre} " +
                            $"supera el stock disponible: {pr.Stock}");


            Elementos.Add(item);
        }


        /// <summary>
        /// Busca un item en la lista de ItemVenta.
        /// </summary>
        /// <param name="item">Objeto de tipo ItemVenta a buscar en la lista.</param>
        /// <returns>int. Indice en la lista o -1 si no existe.</returns>

        internal int ItemExiste(ItemVenta item)
        {
            return Elementos.FindIndex(e => e.Item.Equals(item.Item));
        }
    }
}
