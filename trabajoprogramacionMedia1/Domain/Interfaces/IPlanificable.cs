using System;

namespace trabajoprogramacionMedia1.Domain.Interfaces;

public interface IPlanificable
{
    DateTime Inicio { get; set; }
    DateTime Fin { get; set; }
    int DuracionDias { get; set; }
}
