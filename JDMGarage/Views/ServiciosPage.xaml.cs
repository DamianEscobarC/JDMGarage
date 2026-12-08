using JDMGarage.ViewModels;

namespace JDMGarage.Views
{
    public partial class ServiciosPage : ContentPage
    {
        public ServiciosPage(ServiciosViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
}