using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Sensores.Core.Infraestructura;
using Sensores.Core.Interfaces;
using Sensores.Core.Servicios;

namespace SensoresApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var builder = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // ==== LÓGICA DE SENSORES ====
                    services.AddScoped<ILectorEstadisticas, LectorEstadisticas>();
                    services.AddScoped<ILectorSensores, LectorSensoresJsonSecuencial>();
                    services.AddScoped<IArchivoSalida, ArchivoSalidaCsv>();
                    services.AddScoped<IArchivoSalida, ArchivoSalidaXml>();
                    services.AddScoped<IArchivoEstadisticas, ArchivoEstadisticasJson>();

                    services.AddScoped<ProcesadorSensores>();

                    // ==== FORM ====
                    services.AddScoped<Form1>();
                })
                .Build();

            ApplicationConfiguration.Initialize();
            var form = builder.Services.GetRequiredService<Form1>();
            Application.Run(form);
        }
    }
}
