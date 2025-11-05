using System;
using System.Collections.Generic;
using trabajoprogramacionMedia1.Domain.Interfaces;
using trabajoprogramacionMedia1.Domain.Exceptions;

namespace trabajoprogramacionMedia1.Domain.Entities;

public class Tarea : IPlanificable, IGestionable
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = string.Empty;
    public DateTime Inicio { get; set; } = DateTime.Today;
    public DateTime Fin { get; set; } = DateTime.Today;
    public int DuracionDias { get; set; } = 1;
    public int Prioridad { get; set; } = 3; // 1=Alta, 5=Baja
    public double PorcentajeAvance { get; set; } = 0.0;

    public List<Guid> DependeDe { get; set; } = new(); // Ids de tareas predecesoras
    public double HorasEstimadas { get; set; } = 0;
    public List<AsignacionRecurso> Asignaciones { get; set; } = new();

    public void RegistrarAvance(double porcentaje)
    {
        if (porcentaje < 0 || porcentaje > 100)
            throw new TareaInvalidaException("El avance debe estar entre 0 y 100.");
        PorcentajeAvance = porcentaje;
    }
}
