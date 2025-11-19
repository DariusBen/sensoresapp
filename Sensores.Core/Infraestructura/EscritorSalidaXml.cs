using System.Threading.Channels;
using System.Xml;
using Sensores.Core.Interfaces;
using Sensores.Core.Entidades;

namespace Sensores.Core.Infraestructura;

public  class ArchivoSalidaXml : IArchivoSalida
{
    public string TipoArchivo => "xml";

    public async Task EscribirAsync(ChannelReader<DatosSensor> lectorCanal, string pathDestino, CancellationToken cancellationToken = default)
    {
        var directorio = Path.GetDirectoryName(pathDestino);

        if (!string.IsNullOrWhiteSpace(directorio))
        {
            Directory.CreateDirectory(directorio);
        }

        await using var stream = new FileStream(pathDestino, FileMode.Create, FileAccess.Write, FileShare.Read);

        using var xmlWriter = XmlWriter.Create(stream, new XmlWriterSettings
        {
            Async = true,
            Indent = true
        });

        await xmlWriter.WriteStartDocumentAsync();

        await xmlWriter.WriteStartElementAsync(null, "Sensores", null);

        await foreach (var datosSensor in lectorCanal.ReadAllAsync(cancellationToken))
        {
            await xmlWriter.WriteStartElementAsync(null, "Sensor", null);

            await xmlWriter.WriteElementStringAsync(null, "Indice", null, datosSensor.Indice.ToString());

            await xmlWriter.WriteElementStringAsync(null, "Id", null, datosSensor.Id.ToString());
            
            await xmlWriter.WriteElementStringAsync(null, "Activo", null, datosSensor.Activo.ToString());
            
            await xmlWriter.WriteElementStringAsync(null, "Zona", null, datosSensor.Zona);
            
            await xmlWriter.WriteElementStringAsync(null, "Valor", null, datosSensor.Valor.ToString());

            await xmlWriter.WriteEndElementAsync(); 
        }

        await xmlWriter.WriteEndElementAsync(); 

        await xmlWriter.WriteEndDocumentAsync();

        await xmlWriter.FlushAsync();
    }
}
