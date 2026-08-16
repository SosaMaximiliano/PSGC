using SistemaGestionComercial.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Entidades
{
    public class ClienteRepository : IClienteRepository
    {
        private List<Cliente> Clientes {  get; set; }

        public ClienteRepository()
        {
            Clientes = new List<Cliente>();
        }

        public Cliente? ObtenerCliente(int dniCliente)
        {
            return Clientes.SingleOrDefault(c => c.Dni == dniCliente);
        }

        public Cliente? ObtenerCliente(string idCliente)
        {
            return Clientes.SingleOrDefault(c => c.Id == idCliente);
        }

        public IEnumerable<Cliente> ObtenerTodos()
        {
            return Clientes;
        }

        public void MostrarCliente(string idCliente)
        {
            Cliente? c = ObtenerCliente(idCliente);
            if (c == null)
                throw new ArgumentException("El cliente no existe.");
            Console.WriteLine(c.ToString());
        }

        public void MostrarCliente(int dniCliente)
        {
            Cliente? c = ObtenerCliente(dniCliente);
            if (c == null)
                throw new ArgumentException("El cliente no existe.");
            Console.WriteLine(c.ToString());
        }
    }
}
