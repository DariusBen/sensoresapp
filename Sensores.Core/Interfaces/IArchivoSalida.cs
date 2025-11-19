using System.Threading.Channels;
using Sensores.Core.Entidades;

namespace Sensores.Core.Interfaces;

public interface IArchivoSalida
{
    string TipoArchivo { get; }

    Task EscribirAsync(ChannelReader<DatosSensor> lectorCanal, string pathDestino, CancellationToken cancellationToken = default);
}
