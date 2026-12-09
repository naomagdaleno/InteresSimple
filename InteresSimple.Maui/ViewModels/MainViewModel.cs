using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InteresSimple.Maui.Models;

namespace InteresSimple.Maui.ViewsModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string capital = "";

        [ObservableProperty]
        private string tasa = "";

        [ObservableProperty]
        private string plazo = "";

        [ObservableProperty]
        private string interes = "";

        [ObservableProperty]
        private string importeTotal = "";

        [RelayCommand]
        public void Calcular()
        {
            if (decimal.TryParse(Capital, out decimal p) &&
                decimal.TryParse(Tasa, out decimal r) &&
                decimal.TryParse(Plazo, out decimal t))
            {
                decimal interesCalculado = CalculadoraInteresSimple.CalcularInteresDelPeriodo(p, r, t);
                decimal totalCalculado = CalculadoraInteresSimple.CalcularImporteTotalPagado(p, interesCalculado);

                Interes = interesCalculado.ToString("C2");
                ImporteTotal = totalCalculado.ToString("C2");
            }
        }

        [RelayCommand]
        public void Limpiar()
        {
            Capital = "";
            Tasa = "";
            Plazo = "";
            Interes = "";
            ImporteTotal = "";
        }
    }
}