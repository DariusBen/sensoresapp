using Sensores.Core.Entidades;

namespace Sensores.Core.Interfaces;

public interface ILectorSensores
{
    IAsyncEnumerable<DatosSensor> LeerAsync(string pathOrigen, CancellationToken cancellationToken = default);

}
