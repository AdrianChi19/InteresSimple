using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InteresSimple.Maui.Models;

namespace InteresSimple.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string montoInicial = "";

        [ObservableProperty]
        private string tasaInteres = "";

        [ObservableProperty]
        private string duracionAños = "";

        [ObservableProperty]
        private string interesPeriodo = "";

        [ObservableProperty]
        private string importeTotalPagado = "";

        [RelayCommand]
        private void Calcular()
        {
            if (decimal.TryParse(MontoInicial, out decimal monto) &&
                decimal.TryParse(TasaInteres, out decimal tasa) &&
                int.TryParse(DuracionAños, out int años))
            {
                InteresPeriodo = CalculadoraInteresSimple
                    .CalcularInteresDelPeriodo(monto, tasa, años)
                    .ToString("C2");

                ImporteTotalPagado = CalculadoraInteresSimple
                    .CalcularImporteTotalPagado(monto, tasa, años)
                    .ToString("C2");
            }
        }

        [RelayCommand]
        private void Limpiar()
        {
            MontoInicial = "";
            TasaInteres = "";
            DuracionAños = "";
            InteresPeriodo = "";
            ImporteTotalPagado = "";
        }
    }
}