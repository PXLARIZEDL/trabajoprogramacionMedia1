using System.Text.Json.Serialization;

namespace trabajoprogramacionMedia1.Domain.Entities;

public class RecursoMaterial : Recurso
{
    public string Unidad { get; set; } = "und";
    public decimal CostoUnitario { get; set; } = 0m;
    public decimal Cantidad { get; set; } = 0m;

    [JsonIgnore]
    public decimal CostoTotal => CostoUnitario * Cantidad;
}
