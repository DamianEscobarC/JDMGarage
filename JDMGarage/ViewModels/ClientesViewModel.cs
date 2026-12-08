using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Net.Mail;
using JDMGarage.Models;
using JDMGarage.Services;

namespace JDMGarage.ViewModels
{
    public class ClientesViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;
        private List<Cliente> _todosClientes = new();

        public ObservableCollection<Cliente> Clientes { get; }
            = new();

        private int _idCliente;
        private string _nombre = "";
        private string _apellido = "";
        private string _telefono = "";
        private string _correo = "";
        private string _busqueda = "";
        private string _mensaje = "";

        public string Nombre
        {
            get => _nombre;
            set => SetProperty(ref _nombre, value);
        }

        public string Apellido
        {
            get => _apellido;
            set => SetProperty(ref _apellido, value);
        }

        public string Telefono
        {
            get => _telefono;
            set => SetProperty(ref _telefono, value);
        }

        public string Correo
        {
            get => _correo;
            set => SetProperty(ref _correo, value);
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
                    FiltrarClientes();
            }
        }

        public ICommand CargarDatosCommand { get; }
        public ICommand GuardarCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }
        public ICommand LimpiarCommand { get; }

        public ClientesViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;

            CargarDatosCommand = new Command(
                async () => await CargarClientesAsync());

            GuardarCommand = new Command(
                async () => await GuardarAsync());

            EditarCommand = new Command<Cliente>(Editar);

            EliminarCommand = new Command<Cliente>(
                async cliente => await EliminarAsync(cliente));

            LimpiarCommand = new Command(
                async () => await LimpiarAsync());
        }

        public async Task CargarClientesAsync()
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
                Mensaje = $"Error al cargar clientes: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task ActualizarListadoAsync()
        {
            _todosClientes = await _databaseService
                .ObtenerClientesAsync();

            FiltrarClientes();
        }

        private void FiltrarClientes()
        {
            var resultado = _todosClientes.Where(c =>
                $"{c.Nombre} {c.Apellido} {c.Telefono} {c.Correo}"
                .Contains(Busqueda ?? "",
                    StringComparison.OrdinalIgnoreCase));

            Clientes.Clear();

            foreach (var cliente in resultado)
                Clientes.Add(cliente);
        }

        private async Task GuardarAsync()
        {
            if (IsBusy)
                return;

            if (string.IsNullOrWhiteSpace(Nombre) ||
                string.IsNullOrWhiteSpace(Apellido) ||
                string.IsNullOrWhiteSpace(Telefono))
            {
                Mensaje = "Completa los campos obligatorios.";
                return;
            }

            if (!Telefono.All(c =>
                char.IsDigit(c) || c == '+' ||
                c == ' ' || c == '-' ||
                c == '(' || c == ')') ||
                Telefono.Count(char.IsDigit) < 7)
            {
                Mensaje = "Ingresa un teléfono válido.";
                return;
            }

            if (!string.IsNullOrWhiteSpace(Correo) &&
                !MailAddress.TryCreate(Correo.Trim(), out _))
            {
                Mensaje = "Ingresa un correo electrónico válido.";
                return;
            }

            IsBusy = true;

            bool guardado = false;

            try
            {
                bool esNuevo = _idCliente == 0;

                var cliente = new Cliente
                {
                    IdCliente = _idCliente,
                    Nombre = Nombre.Trim(),
                    Apellido = Apellido.Trim(),
                    Telefono = Telefono.Trim(),
                    Correo = string.IsNullOrWhiteSpace(Correo)
                        ? null : Correo.Trim()
                };

                if (esNuevo)
                    await _databaseService.AgregarClienteAsync(cliente);
                else
                    await _databaseService.ActualizarClienteAsync(cliente);

                guardado = true;

                LimpiarFormulario();

                Mensaje = esNuevo
                    ? "Cliente registrado correctamente."
                    : "Cliente actualizado correctamente.";

                await ActualizarListadoAsync();
            }
            catch (Exception ex)
            {
                Mensaje = guardado
                    ? "Cliente guardado, pero no se pudo actualizar el listado."
                    : $"Error al guardar: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void Editar(Cliente cliente)
        {
            if (IsBusy || cliente == null)
                return;

            _idCliente = cliente.IdCliente;
            Nombre = cliente.Nombre;
            Apellido = cliente.Apellido;
            Telefono = cliente.Telefono;
            Correo = cliente.Correo ?? "";

            Mensaje = "Editando cliente.";
        }

        private async Task EliminarAsync(Cliente cliente)
        {
            if (IsBusy || cliente == null)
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
                    "Eliminar cliente",
                    $"¿Eliminar a {cliente.Nombre} {cliente.Apellido}?",
                    "Eliminar",
                    "Cancelar");

                if (!confirmar)
                    return;

                await _databaseService
                    .EliminarClienteAsync(cliente.IdCliente);

                eliminado = true;

                if (_idCliente == cliente.IdCliente)
                    LimpiarFormulario();

                Mensaje = "Cliente eliminado correctamente.";

                await ActualizarListadoAsync();
            }
            catch (Exception ex)
            {
                Mensaje = eliminado
                    ? "Cliente eliminado, pero no se pudo actualizar el listado."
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
                if (_idCliente != 0)
                {
                    var pagina = Application.Current?.Windows
                        .FirstOrDefault()?.Page;

                    if (pagina == null)
                        return;

                    bool confirmar = await pagina.DisplayAlertAsync(
                        "Cancelar edición",
                        "¿Deseas descartar los cambios del cliente?",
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
            _idCliente = 0;
            Nombre = "";
            Apellido = "";
            Telefono = "";
            Correo = "";
        }
    }
}