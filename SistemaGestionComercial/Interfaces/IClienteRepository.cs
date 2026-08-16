using SistemaGestionComercial.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Interfaces
{
    public interface IClienteRepository
    {
        public void MostrarCliente(string idCliente);
        public Cliente? ObtenerCliente(int dni);
        public Cliente? ObtenerCliente(string id);
        public IEnumerable<Cliente> ObtenerTodos();
    }
}
