using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using JDMGarage.Services;
using JDMGarage.ViewModels;
using JDMGarage.Views;

namespace JDMGarage
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf",
                        "OpenSansRegular");

                    fonts.AddFont("OpenSans-Semibold.ttf",
                        "OpenSansSemibold");
                });

            // Conexion a MySQL
            string servidor = DeviceInfo.Platform == DevicePlatform.Android
                ? "10.0.2.2"
                : "localhost";

            string connectionString =
                $"Server={servidor};Port=3306;" +
                "Database=jdm_garage;User=root;Password=;";

            // Registro de la base de datos
            builder.Services.AddDbContextFactory<ApplicationDbContext>(
                options => options.UseMySql(
                    connectionString,
                    ServerVersion.AutoDetect(connectionString)
                )
            );

            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<DashboardViewModel>();
            builder.Services.AddSingleton<DashboardPage>();
            builder.Services.AddTransient<ClientesViewModel>();
            builder.Services.AddTransient<ClientesPage>();
            builder.Services.AddTransient<VehiculosViewModel>();
            builder.Services.AddTransient<VehiculosPage>();
            builder.Services.AddTransient<ServiciosViewModel>();
            builder.Services.AddTransient<ServiciosPage>();
            builder.Services.AddTransient<OrdenesViewModel>();
            builder.Services.AddTransient<OrdenesPage>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}