using System.Text.Json;
using Sensores.Core.Interfaces;
using Sensores.Core.Entidades;

namespace Sensores.Core.Infraestructura;

public  class ArchivoEstadisticasJson : IArchivoEstadisticas
{
    public async Task EscribirAsync(EstadisticasSensores estadisticas, string pathDestino, CancellationToken cancellationToken = default)
    {
        var directorio = Path.GetDirectoryName(pathDestino);

        if (!string.IsNullOrWhiteSpace(directorio))
        {
            Directory.CreateDirectory(directorio);
        }

        var json = JsonSerializer.Serialize(estadisticas, new JsonSerializerOptions { WriteIndented = true });

        await File.WriteAllTextAsync(pathDestino, json, cancellationToken);
    }
}
