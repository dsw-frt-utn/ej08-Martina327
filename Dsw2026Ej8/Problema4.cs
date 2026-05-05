using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8
{
    internal class Problema4
    {

        public double CalcularPromedio(int? nota1, int? nota2, int? nota3)
        {
            double suma = 0;
            int contador = 0;

            if (nota1 == null && nota2 == null && nota3 == null)
      
            {
                return 0;
            }

            if (nota1 != null && nota1 > 0 && nota1 < 11)
            {
                suma = suma + nota1.Value;
                contador = contador + 1;
            }

           
            if (nota2 != null && nota2 > 0 && nota2 < 11)
            {
                suma = suma + nota2.Value;
                contador = contador + 1;
            }

           
            if (nota3 != null && nota3 > 0 && nota3 < 11)
            {
                suma = suma + nota3.Value;
                contador = contador + 1;
            }

           
            if (contador == 0)
            {
                return 0;
            }

           
            return (double) suma / contador;
        }

    }
}
