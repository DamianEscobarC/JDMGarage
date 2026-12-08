using JDMGarage.ViewModels;

namespace JDMGarage.Views
{
    public partial class ClientesPage : ContentPage
    {
        public ClientesPage(ClientesViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}