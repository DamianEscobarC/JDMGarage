using System.Windows.Input;
using JDMGarage.Services;

namespace JDMGarage.ViewModels
{
    public class DashboardViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;

        private int _totalClientes;
        private int _totalVehiculos;
        private int _totalServicios;
        private int _totalOrdenes;

        private int _ordenesPendientes;
        private int _ordenesEnProceso;
        private int _ordenesCompletadas;
        private int _ordenesCanceladas;

        private long _ingresosTotales;
        private double _promedioOrden;

        private string _estadoConexion = "Conectando...";

        public int TotalClientes
        {
            get => _totalClientes;
            set => SetProperty(ref _totalClientes, value);
        }

        public int TotalVehiculos
        {
            get => _totalVehiculos;
            set => SetProperty(ref _totalVehiculos, value);
        }

        public int TotalServicios
        {
            get => _totalServicios;
            set => SetProperty(ref _totalServicios, value);
        }

        public int TotalOrdenes
        {
            get => _totalOrdenes;
            set => SetProperty(ref _totalOrdenes, value);
        }

        public int OrdenesPendientes
        {
            get => _ordenesPendientes;
            set => SetProperty(ref _ordenesPendientes, value);
        }

        public int OrdenesEnProceso
        {
            get => _ordenesEnProceso;
            set => SetProperty(ref _ordenesEnProceso, value);
        }

        public int OrdenesCompletadas
        {
            get => _ordenesCompletadas;
            set => SetProperty(ref _ordenesCompletadas, value);
        }

        public int OrdenesCanceladas
        {
            get => _ordenesCanceladas;
            set => SetProperty(ref _ordenesCanceladas, value);
        }

        public long IngresosTotales
        {
            get => _ingresosTotales;
            set => SetProperty(ref _ingresosTotales, value);
        }

        public double PromedioOrden
        {
            get => _promedioOrden;
            set => SetProperty(ref _promedioOrden, value);
        }

        public string EstadoConexion
        {
            get => _estadoConexion;
            set => SetProperty(ref _estadoConexion, value);
        }

        
        

        public bool NoEstaOcupado => !IsBusy;

        public ICommand CargarDatosCommand { get; }
        public ICommand IrClientesCommand { get; }
        public ICommand IrVehiculosCommand { get; }
        public ICommand IrServiciosCommand { get; }
        public ICommand IrOrdenesCommand { get; }

        public DashboardViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;

            CargarDatosCommand = new Command(
                async () => await CargarDatosAsync());

            IrClientesCommand = new Command(
                async () => await NavegarAsync("//ClientesPage"));

            IrVehiculosCommand = new Command(
                async () => await NavegarAsync("//VehiculosPage"));

            IrServiciosCommand = new Command(
                async () => await NavegarAsync("//ServiciosPage"));

            IrOrdenesCommand = new Command(
                async () => await NavegarAsync("//OrdenesPage"));
        }

        public async Task CargarDatosAsync()
        {
            if (IsBusy)
                return;

            IsBusy = true;
            EstadoConexion = "Actualizando datos...";

            try
            {
                bool conectado = await _databaseService
                    .ProbarConexionAsync();

                if (!conectado)
                {
                    LimpiarEstadisticas();

                    EstadoConexion = "MySQL desconectado";
                    return;
                }

                TotalClientes = await _databaseService
                    .ContarClientesAsync();

                TotalVehiculos = await _databaseService
                    .ContarVehiculosAsync();

                TotalServicios = await _databaseService
                    .ContarServiciosAsync();

                TotalOrdenes = await _databaseService
                    .ContarOrdenesAsync();

                OrdenesPendientes = await _databaseService
                    .ContarOrdenesPorEstadoAsync("Pendiente");

                OrdenesEnProceso = await _databaseService
                    .ContarOrdenesPorEstadoAsync("En proceso");

                OrdenesCompletadas = await _databaseService
                    .ContarOrdenesPorEstadoAsync("Completado");

                OrdenesCanceladas = await _databaseService
                    .ContarOrdenesPorEstadoAsync("Cancelado");

                IngresosTotales = await _databaseService
                    .CalcularIngresosAsync();

                PromedioOrden = await _databaseService
                    .CalcularPromedioAsync();

                EstadoConexion = "MySQL conectado";
            }
            catch (Exception ex)
            {
                LimpiarEstadisticas();

                EstadoConexion = "Error al cargar los datos.";

                System.Diagnostics.Debug.WriteLine(ex);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void LimpiarEstadisticas()
        {
            TotalClientes = 0;
            TotalVehiculos = 0;
            TotalServicios = 0;
            TotalOrdenes = 0;

            OrdenesPendientes = 0;
            OrdenesEnProceso = 0;
            OrdenesCompletadas = 0;
            OrdenesCanceladas = 0;

            IngresosTotales = 0;
            PromedioOrden = 0;
        }

        private async Task NavegarAsync(string ruta)
        {
            try
            {
                await Shell.Current.GoToAsync(ruta);
            }
            catch (Exception ex)
            {
                EstadoConexion = "Error de navegación.";

                System.Diagnostics.Debug.WriteLine(ex);
            }
        }
    }
}