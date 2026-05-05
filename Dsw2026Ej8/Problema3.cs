using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Problema3
    {
        public string CompararCopias(int originalValue, Product producto)
        {
            int copia = originalValue;
            copia++;

            Product copiaProducto = producto;

            copiaProducto.SetDescription("Nueva descripción");

            return $"{originalValue} - {copia} - {producto.GetDescription()}";
        }
    }
}
