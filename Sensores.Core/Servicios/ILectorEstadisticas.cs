using Sensores.Core.Entidades;

namespace Sensores.Core.Servicios;

public interface ILectorEstadisticas
{
    void LeerDatosSensor(DatosSensor lectura);
    EstadisticasSensores ObtenerResumenSensores();
}
