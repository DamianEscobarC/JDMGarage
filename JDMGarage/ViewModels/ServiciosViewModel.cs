using System.Collections.ObjectModel;
using System.Windows.Input;
using JDMGarage.Models;
using JDMGarage.Services;

namespace JDMGarage.ViewModels
{
    public class ServiciosViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private List<Servicio> _todosServicios = new();

        public ObservableCollection<Servicio> Servicios { get; }
            = new();

        private int _idServicio;
        private string _nombre = "";
        private string _descripcion = "";
        private string _precioBase = "";
        private string _busqueda = "";
        private string _mensaje = "";

        public string Nombre
        {
            get => _nombre;
            set => SetProperty(ref _nombre, value);
        }

        public string Descripcion
        {
            get => _descripcion;
            set => SetProperty(ref _descripcion, value);
        }

        public string PrecioBase
        {
            get => _precioBase;
            set => SetProperty(ref _precioBase, value);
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
                    FiltrarServicios();
            }
        }

        public ICommand CargarDatosCommand { get; }
        public ICommand GuardarCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }
        public ICommand LimpiarCommand { get; }

        public ServiciosViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;

            CargarDatosCommand = new Command(
                async () => await CargarServiciosAsync());

            GuardarCommand = new Command(
                async () => await GuardarAsync());

            EditarCommand = new Command<Servicio>(Editar);

            EliminarCommand = new Command<Servicio>(
                async servicio => await EliminarAsync(servicio));

            LimpiarCommand = new Command(
                async () => await LimpiarAsync());
        }

        public async Task CargarServiciosAsync()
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
                Mensaje = $"Error al cargar servicios: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ActualizarListadoAsync()
        {
            _todosServicios = await _databaseService
                .ObtenerServiciosAsync();

            FiltrarServicios();
        }

        private void FiltrarServicios()
        {
            var resultado = _todosServicios.Where(s =>
                $"{s.Nombre} {s.Descripcion}"
                .Contains(Busqueda ?? "",
                    StringComparison.OrdinalIgnoreCase));

            Servicios.Clear();

            foreach (var servicio in resultado)
                Servicios.Add(servicio);
        }

        private async Task GuardarAsync()
        {
            if (IsBusy)
                return;

            if (string.IsNullOrWhiteSpace(Nombre))
            {
                Mensaje = "Ingresa el nombre del servicio.";
                return;
            }

            if (!int.TryParse(PrecioBase, out int precio) ||
                precio <= 0)
            {
                Mensaje = "Ingresa un precio válido.";
                return;
            }

            IsBusy = true;

            bool guardado = false;

            try
            {
                bool esNuevo = _idServicio == 0;

                var servicio = new Servicio
                {
                    IdServicio = _idServicio,
                    Nombre = Nombre.Trim(),
                    Descripcion =
                        string.IsNullOrWhiteSpace(Descripcion)
                        ? null : Descripcion.Trim(),
                    PrecioBase = precio
                };

                if (esNuevo)
                    await _databaseService.AgregarServicioAsync(servicio);
                else
                    await _databaseService.ActualizarServicioAsync(servicio);

                guardado = true;

                LimpiarFormulario();

                Mensaje = esNuevo
                    ? "Servicio registrado correctamente."
                    : "Servicio actualizado correctamente.";

                await ActualizarListadoAsync();
            }
            catch (Exception ex)
            {
                Mensaje = guardado
                    ? "Servicio guardado, pero no se pudo actualizar el listado."
                    : $"Error al guardar: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void Editar(Servicio servicio)
        {
            if (servicio == null || IsBusy)
                return;

            _idServicio = servicio.IdServicio;
            Nombre = servicio.Nombre;
            Descripcion = servicio.Descripcion ?? "";
            PrecioBase = servicio.PrecioBase.ToString();

            Mensaje = "Editando servicio.";
        }

        private async Task EliminarAsync(Servicio servicio)
        {
            if (servicio == null || IsBusy)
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
                    "Eliminar servicio",
                    $"¿Eliminar {servicio.Nombre}?",
                    "Eliminar",
                    "Cancelar");

                if (!confirmar)
                    return;

                await _databaseService
                    .EliminarServicioAsync(servicio.IdServicio);

                eliminado = true;

                if (_idServicio == servicio.IdServicio)
                    LimpiarFormulario();

                Mensaje = "Servicio eliminado correctamente.";

                await ActualizarListadoAsync();
            }
            catch (Exception ex)
            {
                Mensaje = eliminado
                    ? "Servicio eliminado, pero no se pudo actualizar el listado."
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
                if (_idServicio != 0)
                {
                    var pagina = Application.Current?.Windows
                        .FirstOrDefault()?.Page;

                    if (pagina == null)
                        return;

                    bool confirmar = await pagina.DisplayAlertAsync(
                        "Cancelar edición",
                        "¿Deseas descartar los cambios del servicio?",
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
            _idServicio = 0;
            Nombre = "";
            Descripcion = "";
            PrecioBase = "";
        }
    }
}