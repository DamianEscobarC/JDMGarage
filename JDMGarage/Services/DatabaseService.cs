using Microsoft.EntityFrameworkCore;
using JDMGarage.Models;

namespace JDMGarage.Services
{
    public class DatabaseService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _factory;

        public DatabaseService(
            IDbContextFactory<ApplicationDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<bool> ProbarConexionAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Database.CanConnectAsync();
        }

        // VEHICULOS

        public async Task<List<Vehiculo>> ObtenerVehiculosAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Vehiculos
                .Include(v => v.Cliente)
                .AsNoTracking()
                .ToListAsync();
        }

        // CLIENTES - CONSULTAR

        public async Task<List<Cliente>> ObtenerClientesAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Clientes
                .AsNoTracking()
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        // CLIENTES - CREAR

        public async Task AgregarClienteAsync(Cliente cliente)
        {
            await using var db = await _factory.CreateDbContextAsync();

            db.Clientes.Add(cliente);
            await db.SaveChangesAsync();
        }

        // CLIENTES - ACTUALIZAR

        public async Task ActualizarClienteAsync(Cliente cliente)
        {
            await using var db = await _factory.CreateDbContextAsync();

            db.Clientes.Update(cliente);
            await db.SaveChangesAsync();
        }

        // CLIENTES - ELIMINAR

        public async Task EliminarClienteAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();

            var cliente = await db.Clientes.FindAsync(id);

            if (cliente == null)
                return;

            bool tieneVehiculos = await db.Vehiculos
                .AnyAsync(v => v.IdCliente == id);

            if (tieneVehiculos)
            {
                throw new InvalidOperationException(
                    "No puedes eliminar un cliente con vehículos registrados.");
            }

            db.Clientes.Remove(cliente);
            await db.SaveChangesAsync();
        }
        // VEHICULOS - CREAR

        public async Task AgregarVehiculoAsync(Vehiculo vehiculo)
        {
            await using var db = await _factory.CreateDbContextAsync();

            db.Vehiculos.Add(vehiculo);
            await db.SaveChangesAsync();
        }

        // VEHICULOS - ACTUALIZAR

        public async Task ActualizarVehiculoAsync(Vehiculo vehiculo)
        {
            await using var db = await _factory.CreateDbContextAsync();

            db.Vehiculos.Update(vehiculo);
            await db.SaveChangesAsync();
        }

        // VEHICULOS - ELIMINAR

        public async Task EliminarVehiculoAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();

            var vehiculo = await db.Vehiculos.FindAsync(id);

            if (vehiculo == null)
                return;

            bool tieneOrdenes = await db.OrdenesTrabajo
                .AnyAsync(o => o.IdVehiculo == id);

            if (tieneOrdenes)
            {
                throw new InvalidOperationException(
                    "El vehículo tiene órdenes de trabajo asociadas.");
            }

            db.Vehiculos.Remove(vehiculo);
            await db.SaveChangesAsync();
        }

        // VEHICULOS - VALIDAR PATENTE

        public async Task<bool> ExistePatenteAsync(
            string patente, int idVehiculo)
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Vehiculos.AnyAsync(v =>
                v.Patente == patente &&
                v.IdVehiculo != idVehiculo);
        }
        // SERVICIOS - CONSULTAR

        public async Task<List<Servicio>> ObtenerServiciosAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Servicios
                .AsNoTracking()
                .OrderBy(s => s.Nombre)
                .ToListAsync();
        }

        // SERVICIOS - CREAR

        public async Task AgregarServicioAsync(Servicio servicio)
        {
            await using var db = await _factory.CreateDbContextAsync();

            db.Servicios.Add(servicio);
            await db.SaveChangesAsync();
        }

        // SERVICIOS - ACTUALIZAR

        public async Task ActualizarServicioAsync(Servicio servicio)
        {
            await using var db = await _factory.CreateDbContextAsync();

            db.Servicios.Update(servicio);
            await db.SaveChangesAsync();
        }

        // SERVICIOS - ELIMINAR

        public async Task EliminarServicioAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();

            var servicio = await db.Servicios.FindAsync(id);

            if (servicio == null)
                return;

            bool tieneOrdenes = await db.OrdenesTrabajo
                .AnyAsync(o => o.IdServicio == id);

            if (tieneOrdenes)
            {
                throw new InvalidOperationException(
                    "El servicio tiene órdenes de trabajo asociadas.");
            }

            db.Servicios.Remove(servicio);
            await db.SaveChangesAsync();
        }
        // ORDENES DE TRABAJO - CONSULTAR

        public async Task<List<OrdenTrabajo>> ObtenerOrdenesAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.OrdenesTrabajo
                .Include(o => o.Vehiculo)
                .ThenInclude(v => v.Cliente)
                .Include(o => o.Servicio)
                .AsNoTracking()
                .OrderByDescending(o => o.FechaIngreso)
                .ToListAsync();
        }

        // ORDENES DE TRABAJO - CREAR

        public async Task AgregarOrdenAsync(OrdenTrabajo orden)
        {
            await using var db = await _factory.CreateDbContextAsync();

            db.OrdenesTrabajo.Add(orden);
            await db.SaveChangesAsync();
        }

        // ORDENES DE TRABAJO - ACTUALIZAR

        public async Task ActualizarOrdenAsync(OrdenTrabajo orden)
        {
            await using var db = await _factory.CreateDbContextAsync();

            db.OrdenesTrabajo.Update(orden);
            await db.SaveChangesAsync();
        }

        // ORDENES DE TRABAJO - ELIMINAR

        public async Task EliminarOrdenAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();

            var orden = await db.OrdenesTrabajo.FindAsync(id);

            if (orden == null)
                return;

            db.OrdenesTrabajo.Remove(orden);
            await db.SaveChangesAsync();
        }
        // DASHBOARD - ESTADISTICAS

        public async Task<int> ContarClientesAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Clientes.CountAsync();
        }

        public async Task<int> ContarVehiculosAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Vehiculos.CountAsync();
        }

        public async Task<int> ContarServiciosAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Servicios.CountAsync();
        }

        public async Task<int> ContarOrdenesAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.OrdenesTrabajo.CountAsync();
        }

        public async Task<int> ContarOrdenesPorEstadoAsync(string estado)
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.OrdenesTrabajo
                .CountAsync(o => o.Estado == estado);
        }

        public async Task<long> CalcularIngresosAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.OrdenesTrabajo
                .Where(o => o.Estado == "Completado")
                .SumAsync(o => (long?)o.CostoTotal) ?? 0;
        }

        public async Task<double> CalcularPromedioAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.OrdenesTrabajo
                .Where(o => o.Estado == "Completado")
                .AverageAsync(o => (double?)o.CostoTotal) ?? 0;
        }
    }
}