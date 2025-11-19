using Sensores.Core.Entidades;

namespace Sensores.Core.Interfaces;

public interface IArchivoEstadisticas
{
    Task EscribirAsync(EstadisticasSensores estadisticas, string pathDestino, CancellationToken cancellationToken = default);
}
