namespace trabajoprogramacionMedia1.Domain.Entities;

public class RecursoPersonal : Recurso
{
    public string Rol { get; set; } = string.Empty;
    public decimal CostoHora { get; set; } = 0m;
}
