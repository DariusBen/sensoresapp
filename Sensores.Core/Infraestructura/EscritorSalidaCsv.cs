using System.Text;
using System.Threading.Channels;
using Sensores.Core.Interfaces;
using Sensores.Core.Entidades;

namespace Sensores.Core.Infraestructura;

public  class ArchivoSalidaCsv : IArchivoSalida
{
    public string TipoArchivo => "csv";

    public async Task EscribirAsync(ChannelReader<DatosSensor> lectorCanal,string pathDestino, CancellationToken cancellationToken = default)
    {
        var directorio = Path.GetDirectoryName(pathDestino);

        if (!string.IsNullOrWhiteSpace(directorio))
        {
            Directory.CreateDirectory(directorio);
        }

        await using var stream = new FileStream(pathDestino,FileMode.Create,FileAccess.Write,FileShare.Read);

        await using var writer = new StreamWriter(stream, Encoding.UTF8);

        // Escribo la cabecera del CSV
        await writer.WriteLineAsync("Indice;Id;Activo;Zona;Valor");

        //Mando los datos que llegan
        await foreach (var datosSensor in lectorCanal.ReadAllAsync(cancellationToken))
        {
            var linea = string.Join(';', new[]
            {
                datosSensor.Indice.ToString(),
                datosSensor.Id.ToString(),
                datosSensor.Activo ? "1" : "0",
                datosSensor.Zona,
                datosSensor.Valor.ToString()
            });

            await writer.WriteLineAsync(linea);
        }

        await writer.FlushAsync();
    }
}
