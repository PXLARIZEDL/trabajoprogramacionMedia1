using System;

namespace trabajoprogramacionMedia1.Domain.Entities;

public class AsignacionRecurso
{
    public Guid RecursoPersonalId { get; set; }
    public double Horas { get; set; } = 0;
}
