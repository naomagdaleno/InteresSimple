using System;
using System.Collections.Generic;
using System.Text;

namespace InteresSimple.Maui.Models
{
    public static class CalculadoraInteresSimple
    {
        public static double CalcularInteresSimple(double capital, double tasaInteres, double tiempo)
        {
            // Fórmula del interés simple: I = C * r * t
            double interes = capital * (tasaInteres / 100) * tiempo;
            return interes;
        }
        public static double CalculadoraImporteTotalPagado(double capital, double interes)
        {
            // Monto total = Capital + Interés
            double montoTotal = capital + interes;
            return montoTotal;

        }
    }
}
