using Sensores.Core.Entidades;

namespace Sensores.Core.Servicios;

public class LectorEstadisticas : ILectorEstadisticas
{
    private decimal _sumaTotal;
    private int _cantidadTotal;
    private Guid _idSensorMaximo;
    private decimal _valorMaximo = decimal.MinValue;
    private readonly Dictionary<string, (decimal suma, int cantidad)> _acumuladoPorZona = new Dictionary<string, (decimal suma, int cantidad)>();
    private readonly Dictionary<string, int> _activosPorZona = new Dictionary<string, int>();

    public void LeerDatosSensor(DatosSensor lectura)
    {
        _sumaTotal += lectura.Valor;

        _cantidadTotal++;

        //Para obtener el maximo valor y su Id asociado
        if (lectura.Valor > _valorMaximo)
        {
            _valorMaximo = lectura.Valor;

            _idSensorMaximo = lectura.Id;
        }

        //Acumulado por zona
        if (!_acumuladoPorZona.TryGetValue(lectura.Zona, out var datos))
        {
            datos = (0m, 0);
        }

        datos.suma += lectura.Valor;

        datos.cantidad++;

        _acumuladoPorZona[lectura.Zona] = datos;

        //Activos por zona
        if (lectura.Activo)
        {
            _activosPorZona.TryGetValue(lectura.Zona, out int actual);

            _activosPorZona[lectura.Zona] = actual + 1;
        }
    }

    public EstadisticasSensores ObtenerResumenSensores()
    {

        var listadoPromedios = this.ObtenerListadoPromedios();

        var listadoActivos = this.ObtenerListadoActivos();

        return new EstadisticasSensores
        {
            IdSensorMaximo = _idSensorMaximo,
            ValorMaximo = _valorMaximo,
            ValorMedio = _cantidadTotal == 0 ? 0 : _sumaTotal / _cantidadTotal,
            PromedioZonas = listadoPromedios,
            ActivosZonas = listadoActivos
        };
    }

    private List<ActivosZona> ObtenerListadoActivos()
    {
        var listadoActivos = new List<ActivosZona>();

        foreach (var itemActivosPorZona in _activosPorZona)
        {
            listadoActivos.Add(new ActivosZona
            {
                Zona = itemActivosPorZona.Key,
                CantidadActivos = itemActivosPorZona.Value
            });
        }

        return listadoActivos;
    }

    private List<PromedioZona> ObtenerListadoPromedios()
    {
        var listadoPromedios = new List<PromedioZona>();

        foreach (var itemAcumuladoPorZona in _acumuladoPorZona)
        {
            var (suma, cantidad) = itemAcumuladoPorZona.Value;

            listadoPromedios.Add(new PromedioZona
            {
                Zona = itemAcumuladoPorZona.Key,
                ValorMedio = cantidad == 0 ? 0 : suma / cantidad
            });
        }

        return listadoPromedios;
    }
}
