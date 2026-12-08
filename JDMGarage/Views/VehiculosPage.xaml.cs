using JDMGarage.ViewModels;

namespace JDMGarage.Views
{
    public partial class VehiculosPage : ContentPage
    {
        public VehiculosPage(VehiculosViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}