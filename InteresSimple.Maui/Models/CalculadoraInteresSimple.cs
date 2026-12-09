using System;
using System.Collections.Generic;
using System.Text;

namespace InteresSimple.Maui.Models
{
    public static class CalculadoraInteresSimple
    {
        public static decimal CalcularInteresDelPeriodo(decimal capital, decimal tasaInteres, decimal tiempo)
        {
            decimal interes = capital * (tasaInteres / 100m) * tiempo;
            return interes;
        }

        public static decimal CalcularImporteTotalPagado(decimal capital, decimal interes)
        {
            decimal importeTotal = capital + interes;
            return importeTotal;
        }
    }
}

