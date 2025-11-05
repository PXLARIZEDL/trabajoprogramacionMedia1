using System;

namespace trabajoprogramacionMedia1.Domain.Entities;

public abstract class Recurso
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = string.Empty;
}
