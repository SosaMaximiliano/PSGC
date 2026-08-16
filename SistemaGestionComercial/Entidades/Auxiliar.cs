using SistemaGestionComercial.Entidades.Abstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaGestionComercial.Entidades
{
    public static class Auxiliar
    {
        public static int IdNum { get; set; }
        public static string GenerarId()
        {
            return (IdNum += 1).ToString();
        }

    }
}
