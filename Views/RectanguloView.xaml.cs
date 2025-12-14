using AreaRectanguloApp.ViewModels;

namespace AreaRectanguloApp.Views;

public partial class RectanguloView : ContentPage
{
    public RectanguloView()
    {
        InitializeComponent();
        BindingContext = new RectanguloViewModel();
    }
}
