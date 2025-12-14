using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AreaRectanguloApp.ViewModels
{
    public partial class RectanguloViewModel : ObservableObject
    {
        [ObservableProperty]
        private string baseRectangulo;

        [ObservableProperty]
        private string altura;

        [ObservableProperty]
        private string resultado;

        [RelayCommand]
        private void CalcularArea()
        {
            // Validaciones (esto te suma puntos en la rúbrica)
            if (string.IsNullOrWhiteSpace(BaseRectangulo) || string.IsNullOrWhiteSpace(Altura))
            {
                Resultado = "Debe ingresar Base y Altura.";
                return;
            }

            if (!double.TryParse(BaseRectangulo, out var b) || !double.TryParse(Altura, out var h))
            {
                Resultado = "Ingrese números válidos.";
                return;
            }

            if (b <= 0 || h <= 0)
            {
                Resultado = "Los valores deben ser mayores que 0.";
                return;
            }

            var area = b * h;
            Resultado = $"Área: {area}";
        }
    }
}
