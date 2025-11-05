using System;
using System.Collections.Generic;
using System.Linq;
using trabajoprogramacionMedia1.Domain.Exceptions;

namespace trabajoprogramacionMedia1.Domain.Entities;

public class Proyecto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = string.Empty;
    public string Cliente { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; } = DateTime.Today;
    public DateTime? FechaFinCompromiso { get; set; } = null;

    public List<Tarea> Tareas { get; set; } = new();
    public List<RecursoPersonal> Personal { get; set; } = new();
    public List<RecursoMaterial> Materiales { get; set; } = new();

    public Tarea AgregarTarea(string nombre, DateTime inicio, int duracionDias, int prioridad = 3)
    {
        var t = new Tarea
        {
            Nombre = nombre,
            Inicio = inicio,
            DuracionDias = duracionDias,
            Fin = inicio.AddDays(duracionDias),
            Prioridad = prioridad
        };
        Tareas.Add(t);
        return t;
    }

    public void AsignarPersonal(Guid tareaId, Guid recursoPersonalId, double horas)
    {
        var tarea = Tareas.FirstOrDefault(t => t.Id == tareaId)
            ?? throw new TareaInvalidaException("Tarea no encontrada.");

        if (!Personal.Any(p => p.Id == recursoPersonalId))
            throw new TareaInvalidaException("Recurso personal no existe en el proyecto.");

        tarea.Asignaciones.Add(new AsignacionRecurso { RecursoPersonalId = recursoPersonalId, Horas = horas });
    }

    public void RegistrarAvance(Guid tareaId, double porcentaje)
    {
        var tarea = Tareas.FirstOrDefault(t => t.Id == tareaId)
            ?? throw new TareaInvalidaException("Tarea no encontrada.");
        tarea.RegistrarAvance(porcentaje);
    }

    public decimal CalcularPresupuesto()
    {
        decimal costoManoObra = 0m;

        foreach (var t in Tareas)
        {
            foreach (var a in t.Asignaciones)
            {
                var per = Personal.FirstOrDefault(p => p.Id == a.RecursoPersonalId);
                if (per != null)
                    costoManoObra += per.CostoHora * (decimal)a.Horas;
            }
        }

        decimal costoMateriales = Materiales.Sum(m => m.CostoTotal);
        return costoManoObra + costoMateriales;
    }

    public IEnumerable<Tarea> CronogramaOrdenado() =>
        Tareas.OrderBy(t => t.Inicio).ThenBy(t => t.Prioridad);

    public List<Tarea> RutaCritica()
    {
        var dict = Tareas.ToDictionary(t => t.Id, t => t);
        var memoEF = new Dictionary<Guid, DateTime>();

        DateTime EF(Guid id)
        {
            if (memoEF.TryGetValue(id, out var cached)) return cached;
            var t = dict[id];
            DateTime es = t.Inicio;
            if (t.DependeDe.Count > 0)
                es = t.DependeDe.Select(d => EF(d)).Max();
            var ef = es.AddDays(t.DuracionDias);
            memoEF[id] = ef;
            return ef;
        }

        foreach (var t in Tareas) EF(t.Id);
        var proyectoFin = memoEF.Values.DefaultIfEmpty(FechaInicio).Max();

        var candidatos = Tareas.Where(t => memoEF[t.Id] == proyectoFin).ToList();
        if (!candidatos.Any()) return new List<Tarea>();

        var ruta = new List<Tarea>();
        var actual = candidatos.OrderBy(t => t.Inicio).First();

        while (true)
        {
            ruta.Insert(0, actual);
            if (actual.DependeDe.Count == 0) break;
            DateTime esActual = actual.DependeDe.Select(d => memoEF[d]).Max();
            var pred = actual.DependeDe.Select(id => dict[id]).FirstOrDefault(t => memoEF[t.Id] == esActual);
            if (pred == null) break;
            actual = pred;
        }

        return ruta;
    }
}
