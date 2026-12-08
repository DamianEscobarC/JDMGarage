using System.Collections.ObjectModel;
using System.Windows.Input;
using JDMGarage.Models;
using JDMGarage.Services;

namespace JDMGarage.ViewModels
{
    public class OrdenesViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private List<OrdenTrabajo> _todasOrdenes = new();

        public ObservableCollection<OrdenTrabajo> Ordenes { get; }
            = new();

        public ObservableCollection<Vehiculo> Vehiculos { get; }
            = new();

        public ObservableCollection<Servicio> Servicios { get; }
            = new();

        public List<string> Estados { get; } = new()
        {
            "Pendiente",
            "En proceso",
            "Completado",
            "Cancelado"
        };

        public List<string> FiltrosEstado { get; } = new()
        {
            "Todas",
            "Pendiente",
            "En proceso",
            "Completado",
            "Cancelado"
        };

        private int _idOrden;
        private Vehiculo? _vehiculoSeleccionado;
        private Servicio? _servicioSeleccionado;
        private DateTime _fechaIngreso = DateTime.Today;
        private string _estado = "Pendiente";
        private string _costoTotal = "";
        private string _observaciones = "";
        private string _busqueda = "";
        private string _mensaje = "";
        private string _filtroEstado = "Todas";

        public Vehiculo? VehiculoSeleccionado
        {
            get => _vehiculoSeleccionado;
            set => SetProperty(ref _vehiculoSeleccionado, value);
        }

        public Servicio? ServicioSeleccionado
        {
            get => _servicioSeleccionado;
            set
            {
                if (SetProperty(ref _servicioSeleccionado, value))
                {
                    if (value != null)
                        CostoTotal = value.PrecioBase.ToString();
                }
            }
        }

        public DateTime FechaIngreso
        {
            get => _fechaIngreso;
            set => SetProperty(ref _fechaIngreso, value);
        }

        public string Estado
        {
            get => _estado;
            set => SetProperty(ref _estado, value);
        }

        public string CostoTotal
        {
            get => _costoTotal;
            set => SetProperty(ref _costoTotal, value);
        }

        public string Observaciones
        {
            get => _observaciones;
            set => SetProperty(ref _observaciones, value);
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
                    FiltrarOrdenes();
            }
        }

        public string FiltroEstado
        {
            get => _filtroEstado;
            set
            {
                if (SetProperty(ref _filtroEstado, value))
                    FiltrarOrdenes();
            }
        }

        public ICommand CargarDatosCommand { get; }
        public ICommand GuardarCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }
        public ICommand LimpiarCommand { get; }

        public OrdenesViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;

            CargarDatosCommand = new Command(
                async () => await CargarDatosAsync());

            GuardarCommand = new Command(
                async () => await GuardarAsync());

            EditarCommand = new Command<OrdenTrabajo>(Editar);

            EliminarCommand = new Command<OrdenTrabajo>(
                async orden => await EliminarAsync(orden));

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
                Mensaje = $"Error al cargar órdenes: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ActualizarListadoAsync()
        {
            int? idVehiculo = VehiculoSeleccionado?.IdVehiculo;
            int? idServicio = ServicioSeleccionado?.IdServicio;
            string costoAnterior = CostoTotal;

            var vehiculos = await _databaseService
                .ObtenerVehiculosAsync();

            var servicios = await _databaseService
                .ObtenerServiciosAsync();

            var ordenes = await _databaseService
                .ObtenerOrdenesAsync();

            Vehiculos.Clear();

            foreach (var vehiculo in vehiculos)
                Vehiculos.Add(vehiculo);

            Servicios.Clear();

            foreach (var servicio in servicios)
                Servicios.Add(servicio);

            VehiculoSeleccionado = Vehiculos.FirstOrDefault(
                v => v.IdVehiculo == idVehiculo);

            ServicioSeleccionado = Servicios.FirstOrDefault(
                s => s.IdServicio == idServicio);

            CostoTotal = costoAnterior;

            _todasOrdenes = ordenes;

            FiltrarOrdenes();
        }

        private void FiltrarOrdenes()
        {
            var resultado = _todasOrdenes.Where(o =>
                ($"{o.IdOrden} {o.Vehiculo?.Marca} " +
                 $"{o.Vehiculo?.Modelo} {o.Vehiculo?.Patente} " +
                 $"{o.Servicio?.Nombre} {o.Estado} " +
                 $"{o.Vehiculo?.Cliente?.Nombre} " +
                 $"{o.Vehiculo?.Cliente?.Apellido}")
                .Contains(Busqueda ?? "",
                    StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(FiltroEstado) &&
                FiltroEstado != "Todas")
            {
                resultado = resultado.Where(
                    o => o.Estado == FiltroEstado);
            }

            Ordenes.Clear();

            foreach (var orden in resultado)
                Ordenes.Add(orden);
        }

        private async Task GuardarAsync()
        {
            if (IsBusy)
                return;

            if (VehiculoSeleccionado == null ||
                ServicioSeleccionado == null)
            {
                Mensaje = "Selecciona un vehículo y un servicio.";
                return;
            }

            if (!Estados.Contains(Estado))
            {
                Mensaje = "Selecciona un estado válido.";
                return;
            }

            if (!int.TryParse(CostoTotal, out int costo) ||
                costo < 0)
            {
                Mensaje = "Ingresa un costo válido.";
                return;
            }

            IsBusy = true;

            bool guardado = false;

            try
            {
                bool esNueva = _idOrden == 0;

                var orden = new OrdenTrabajo
                {
                    IdOrden = _idOrden,
                    IdVehiculo = VehiculoSeleccionado.IdVehiculo,
                    IdServicio = ServicioSeleccionado.IdServicio,
                    FechaIngreso = FechaIngreso.Date,
                    Estado = Estado,
                    CostoTotal = costo,
                    Observaciones =
                        string.IsNullOrWhiteSpace(Observaciones)
                        ? null : Observaciones.Trim()
                };

                if (esNueva)
                    await _databaseService.AgregarOrdenAsync(orden);
                else
                    await _databaseService.ActualizarOrdenAsync(orden);

                guardado = true;

                LimpiarFormulario();

                Mensaje = esNueva
                    ? "Orden registrada correctamente."
                    : "Orden actualizada correctamente.";

                await ActualizarListadoAsync();
            }
            catch (Exception ex)
            {
                Mensaje = guardado
                    ? "Orden guardada, pero no se pudo actualizar el listado."
                    : $"Error al guardar: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void Editar(OrdenTrabajo orden)
        {
            if (orden == null || IsBusy)
                return;

            _idOrden = orden.IdOrden;

            VehiculoSeleccionado = Vehiculos.FirstOrDefault(
                v => v.IdVehiculo == orden.IdVehiculo);

            ServicioSeleccionado = Servicios.FirstOrDefault(
                s => s.IdServicio == orden.IdServicio);

            FechaIngreso = orden.FechaIngreso;
            Estado = orden.Estado;
            CostoTotal = orden.CostoTotal.ToString();
            Observaciones = orden.Observaciones ?? "";

            Mensaje = $"Editando orden #{orden.IdOrden}.";
        }

        private async Task EliminarAsync(OrdenTrabajo orden)
        {
            if (orden == null || IsBusy)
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
                    "Eliminar orden",
                    $"¿Eliminar la orden #{orden.IdOrden}?",
                    "Eliminar",
                    "Cancelar");

                if (!confirmar)
                    return;

                await _databaseService
                    .EliminarOrdenAsync(orden.IdOrden);

                eliminado = true;

                if (_idOrden == orden.IdOrden)
                    LimpiarFormulario();

                Mensaje = "Orden eliminada correctamente.";

                await ActualizarListadoAsync();
            }
            catch (Exception ex)
            {
                Mensaje = eliminado
                    ? "Orden eliminada, pero no se pudo actualizar el listado."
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
                if (_idOrden != 0)
                {
                    var pagina = Application.Current?.Windows
                        .FirstOrDefault()?.Page;

                    if (pagina == null)
                        return;

                    bool confirmar = await pagina.DisplayAlertAsync(
                        "Cancelar edición",
                        "¿Deseas descartar los cambios de la orden?",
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
            _idOrden = 0;
            VehiculoSeleccionado = null;
            ServicioSeleccionado = null;
            FechaIngreso = DateTime.Today;
            Estado = "Pendiente";
            CostoTotal = "";
            Observaciones = "";
        }
    }
}