using System.Collections.ObjectModel;
using System.Windows.Input;
using JDMGarage.Models;
using JDMGarage.Services;

namespace JDMGarage.ViewModels
{
    public class VehiculosViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private List<Vehiculo> _todosVehiculos = new();

        public ObservableCollection<Vehiculo> Vehiculos { get; }
            = new();

        public ObservableCollection<Cliente> Clientes { get; }
            = new();

        private int _idVehiculo;
        private Cliente? _clienteSeleccionado;
        private string _marca = "";
        private string _modelo = "";
        private string _anio = "";
        private string _patente = "";
        private string _motor = "";
        private string _kilometraje = "";
        private string _color = "";
        private string _busqueda = "";
        private string _mensaje = "";

        public Cliente? ClienteSeleccionado
        {
            get => _clienteSeleccionado;
            set => SetProperty(ref _clienteSeleccionado, value);
        }

        public string Marca
        {
            get => _marca;
            set => SetProperty(ref _marca, value);
        }

        public string Modelo
        {
            get => _modelo;
            set => SetProperty(ref _modelo, value);
        }

        public string Anio
        {
            get => _anio;
            set => SetProperty(ref _anio, value);
        }

        public string Patente
        {
            get => _patente;
            set => SetProperty(ref _patente, value);
        }

        public string Motor
        {
            get => _motor;
            set => SetProperty(ref _motor, value);
        }

        public string Kilometraje
        {
            get => _kilometraje;
            set => SetProperty(ref _kilometraje, value);
        }

        public string Color
        {
            get => _color;
            set => SetProperty(ref _color, value);
        }

        public string Mensaje
        {
            get => _mensaje;
            set => SetProperty(ref _mensaje, value);
        }

        public string Busqueda
        {
            get => _busqueda;
            set
            {
                if (SetProperty(ref _busqueda, value))
                    FiltrarVehiculos();
            }
        }

        public ICommand CargarDatosCommand { get; }
        public ICommand GuardarCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }
        public ICommand LimpiarCommand { get; }

        public VehiculosViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;

            CargarDatosCommand = new Command(
                async () => await CargarDatosAsync());

            GuardarCommand = new Command(
                async () => await GuardarAsync());

            EditarCommand = new Command<Vehiculo>(Editar);

            EliminarCommand = new Command<Vehiculo>(
                async vehiculo => await EliminarAsync(vehiculo));

            LimpiarCommand = new Command(
                async () => await LimpiarAsync());
        }

        public async Task CargarDatosAsync()
        {
            if (IsBusy)
                return;

            IsBusy = true;

            try
            {
                Mensaje = "";
                await ActualizarListadoAsync();
            }
            catch (Exception ex)
            {
                Mensaje = $"Error al cargar vehículos: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ActualizarListadoAsync()
        {
            int? idCliente = ClienteSeleccionado?.IdCliente;

            var clientes = await _databaseService
                .ObtenerClientesAsync();

            var vehiculos = await _databaseService
                .ObtenerVehiculosAsync();

            Clientes.Clear();

            foreach (var cliente in clientes)
                Clientes.Add(cliente);

            ClienteSeleccionado = Clientes.FirstOrDefault(
                c => c.IdCliente == idCliente);

            _todosVehiculos = vehiculos;

            FiltrarVehiculos();
        }

        private void FiltrarVehiculos()
        {
            var resultado = _todosVehiculos.Where(v =>
                $"{v.Marca} {v.Modelo} {v.Patente} {v.Motor} {v.Cliente?.NombreCompleto}"
                .Contains(Busqueda ?? "",
                    StringComparison.OrdinalIgnoreCase));

            Vehiculos.Clear();

            foreach (var vehiculo in resultado)
                Vehiculos.Add(vehiculo);
        }

        private async Task GuardarAsync()
        {
            if (IsBusy)
                return;

            if (ClienteSeleccionado == null ||
                string.IsNullOrWhiteSpace(Marca) ||
                string.IsNullOrWhiteSpace(Modelo) ||
                string.IsNullOrWhiteSpace(Patente) ||
                string.IsNullOrWhiteSpace(Motor))
            {
                Mensaje = "Completa los campos obligatorios.";
                return;
            }

            if (!int.TryParse(Anio, out int anio) ||
                anio < 1900 ||
                anio > DateTime.Now.Year + 1)
            {
                Mensaje = "Ingresa un año válido.";
                return;
            }

            if (!int.TryParse(Kilometraje, out int kilometraje) ||
                kilometraje < 0)
            {
                Mensaje = "Ingresa un kilometraje válido.";
                return;
            }

            string patente = Patente.Trim()
                .ToUpperInvariant()
                .Replace(" ", "")
                .Replace("-", "");

            if (patente.Length < 5 ||
                patente.Length > 8 ||
                !patente.All(char.IsLetterOrDigit))
            {
                Mensaje = "Ingresa una patente válida.";
                return;
            }

            IsBusy = true;

            bool guardado = false;

            try
            {
                bool existe = await _databaseService
                    .ExistePatenteAsync(patente, _idVehiculo);

                if (existe)
                {
                    Mensaje = "La patente ya está registrada.";
                    return;
                }

                bool esNuevo = _idVehiculo == 0;

                var vehiculo = new Vehiculo
                {
                    IdVehiculo = _idVehiculo,
                    IdCliente = ClienteSeleccionado.IdCliente,
                    Marca = Marca.Trim(),
                    Modelo = Modelo.Trim(),
                    Anio = anio,
                    Patente = patente,
                    Motor = Motor.Trim(),
                    Kilometraje = kilometraje,
                    Color = string.IsNullOrWhiteSpace(Color)
                        ? null : Color.Trim()
                };

                if (esNuevo)
                    await _databaseService.AgregarVehiculoAsync(vehiculo);
                else
                    await _databaseService.ActualizarVehiculoAsync(vehiculo);

                guardado = true;

                LimpiarFormulario();

                Mensaje = esNuevo
                    ? "Vehículo registrado correctamente."
                    : "Vehículo actualizado correctamente.";

                await ActualizarListadoAsync();
            }
            catch (Exception ex)
            {
                Mensaje = guardado
                    ? "Vehículo guardado, pero no se pudo actualizar el listado."
                    : $"Error al guardar: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void Editar(Vehiculo vehiculo)
        {
            if (IsBusy || vehiculo == null)
                return;

            _idVehiculo = vehiculo.IdVehiculo;

            ClienteSeleccionado = Clientes.FirstOrDefault(
                c => c.IdCliente == vehiculo.IdCliente);

            Marca = vehiculo.Marca;
            Modelo = vehiculo.Modelo;
            Anio = vehiculo.Anio.ToString();
            Patente = vehiculo.Patente;
            Motor = vehiculo.Motor;
            Kilometraje = vehiculo.Kilometraje.ToString();
            Color = vehiculo.Color ?? "";

            Mensaje = "Editando vehículo.";
        }

        private async Task EliminarAsync(Vehiculo vehiculo)
        {
            if (IsBusy || vehiculo == null)
                return;

            IsBusy = true;

            bool eliminado = false;

            try
            {
                var pagina = Application.Current?.Windows
                    .FirstOrDefault()?.Page;

                if (pagina == null)
                    return;

                bool confirmar = await pagina.DisplayAlertAsync(
                    "Eliminar vehículo",
                    $"¿Eliminar {vehiculo.Marca} {vehiculo.Modelo}?",
                    "Eliminar",
                    "Cancelar");

                if (!confirmar)
                    return;

                await _databaseService
                    .EliminarVehiculoAsync(vehiculo.IdVehiculo);

                eliminado = true;

                if (_idVehiculo == vehiculo.IdVehiculo)
                    LimpiarFormulario();

                Mensaje = "Vehículo eliminado correctamente.";

                await ActualizarListadoAsync();
            }
            catch (Exception ex)
            {
                Mensaje = eliminado
                    ? "Vehículo eliminado, pero no se pudo actualizar el listado."
                    : $"Error al eliminar: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LimpiarAsync()
        {
            if (IsBusy)
                return;

            IsBusy = true;

            try
            {
                if (_idVehiculo != 0)
                {
                    var pagina = Application.Current?.Windows
                        .FirstOrDefault()?.Page;

                    if (pagina == null)
                        return;

                    bool confirmar = await pagina.DisplayAlertAsync(
                        "Cancelar edición",
                        "¿Deseas descartar los cambios del vehículo?",
                        "Sí",
                        "No");

                    if (!confirmar)
                        return;
                }

                LimpiarFormulario();
                Mensaje = "";
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void LimpiarFormulario()
        {
            _idVehiculo = 0;
            ClienteSeleccionado = null;
            Marca = "";
            Modelo = "";
            Anio = "";
            Patente = "";
            Motor = "";
            Kilometraje = "";
            Color = "";
        }
    }
}