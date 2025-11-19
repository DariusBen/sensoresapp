using System.Text.Json.Serialization;

namespace Sensores.Core.Entidades;

public  class DatosSensor
{
    [JsonPropertyName("index")]
    public int Indice { get; set; }

    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("isActive")]
    public bool Activo { get; set; }

    [JsonPropertyName("zone")]
    public string Zona { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public decimal Valor { get; set; }
}
