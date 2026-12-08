using JDMGarage.ViewModels;

namespace JDMGarage.Views
{
    public partial class OrdenesPage : ContentPage
    {
        public OrdenesPage(OrdenesViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}