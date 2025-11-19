namespace Sensores.Core.Entidades;

public  class EstadisticasSensores
{
    public Guid IdSensorMaximo { get; set; }
    public decimal ValorMaximo { get; set; }
    public decimal ValorMedio { get; set; }
    public List<PromedioZona> PromedioZonas { get; set; } = new List<PromedioZona>();
    public List<ActivosZona> ActivosZonas { get; set; } = new List<ActivosZona>();

}
