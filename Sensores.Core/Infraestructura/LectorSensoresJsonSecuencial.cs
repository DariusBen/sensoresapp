using System.Text.Json;
using System.Text.Json.Serialization;
using Sensores.Core.Interfaces;
using Sensores.Core.Entidades;

namespace Sensores.Core.Infraestructura;

public  class LectorSensoresJsonSecuencial : ILectorSensores
{
    public async IAsyncEnumerable<DatosSensor> LeerAsync(string pathOrigen, CancellationToken cancellationToken = default)
    {
        await using var streamJsonOrigen = File.OpenRead(pathOrigen);

        //configuro JsonSerializer para que ignore mayusculas/minusculas y convierta numeros en strings
        var opciones = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        await foreach (var lectura in JsonSerializer.DeserializeAsyncEnumerable<DatosSensor>(streamJsonOrigen, opciones, cancellationToken))
        {
            if (lectura is not null)
                yield return lectura;
        }
    }
}
