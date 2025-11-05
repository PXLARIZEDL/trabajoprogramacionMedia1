using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using trabajoprogramacionMedia1.Domain.Entities;
using trabajoprogramacionMedia1.Domain.Exceptions;
using trabajoprogramacionMedia1.Infrastructure;

namespace trabajoprogramacionMedia1.Application;

public static class App
{
    static List<Proyecto> _proyectos = new();
    static string dataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ConstructoraAppData");
    static string jsonPath = Path.Combine(dataDir, "proyectos.json");
    static string xmlPath = Path.Combine(dataDir, "proyectos.xml");

    public static void Run()
    {
        try
        {
            _proyectos = Persistencia.CargarJson(jsonPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[WARN] No se pudo cargar JSON: {ex.Message}. Se intentará XML...");
            try { _proyectos = Persistencia.CargarXml(xmlPath); }
            catch { _proyectos = new List<Proyecto>(); }
        }

        while (true)
        {
            MostrarMenu();
            Console.Write("Elija una opción: ");
            var op = Console.ReadLine();

            try
            {
                switch (op)
                {
                    case "1": OpcionCrearProyecto(); break;
                    case "2": OpcionAgregarTarea(); break;
                    case "3": OpcionAsignarPersonal(); break;
                    case "4": OpcionRegistrarAvance(); break;
                    case "5": OpcionCalcularPresupuesto(); break;
                    case "6": OpcionVerCronograma(); break;
                    case "7": OpcionMaterialesUtilizados(); break;
                    case "8": OpcionReporteProyecto(); break;
                    case "9": OpcionSalir(); return;
                    default: Console.WriteLine("Opción no válida."); break;
                }
            }
            catch (ProyectoNoEncontradoException ex) { Console.WriteLine("[Error] " + ex.Message); }
            catch (TareaInvalidaException ex) { Console.WriteLine("[Error] " + ex.Message); }
            catch (Exception ex) { Console.WriteLine("[Error inesperado] " + ex.Message); }

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }

    // ==== Menú y opciones ====

    static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("=== Sistema de Gestión de Proyectos (Constructora) ===");
        Console.WriteLine("1. Crear nuevo proyecto");
        Console.WriteLine("2. Agregar tarea");
        Console.WriteLine("3. Asignar personal");
        Console.WriteLine("4. Registrar avance");
        Console.WriteLine("5. Calcular presupuesto");
        Console.WriteLine("6. Ver cronograma");
        Console.WriteLine("7. Materiales utilizados");
        Console.WriteLine("8. Reporte de proyecto");
        Console.WriteLine("9. Salir");
        Console.WriteLine();
    }

    static Proyecto SeleccionarProyecto()
    {
        if (_proyectos.Count == 0) throw new ProyectoNoEncontradoException("No hay proyectos creados.");
        for (int i = 0; i < _proyectos.Count; i++)
            Console.WriteLine($"{i + 1}. {_proyectos[i].Nombre} (Cliente: {_proyectos[i].Cliente})");
        Console.Write("Seleccione proyecto: ");
        if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 1 || idx > _proyectos.Count)
            throw new ProyectoNoEncontradoException("Selección inválida.");
        return _proyectos[idx - 1];
    }

    static void OpcionCrearProyecto()
    {
        var nombre = Input.ReadNonEmpty("Nombre del proyecto: ");
        var cliente = Input.ReadNonEmpty("Cliente: ");
        var inicio = Input.ReadDate("Fecha de inicio (yyyy-MM-dd): ");
        var fin = Input.ReadNullableDate("Fecha fin compromiso (yyyy-MM-dd) [opcional]: ");

        var p = new Proyecto { Nombre = nombre, Cliente = cliente, FechaInicio = inicio, FechaFinCompromiso = fin };
        _proyectos.Add(p);
        Guardar();
        Console.WriteLine("✅ Proyecto creado con éxito.");
    }


    static void OpcionAgregarTarea()
    {
        var p = SeleccionarProyecto();

        var nombre = Input.ReadNonEmpty("Nombre de la tarea: ");
        var inicio = Input.ReadDate("Inicio (yyyy-MM-dd): ");
        var dur = Input.ReadInt("Duración (días): ", min: 1);
        var pri = Input.ReadInt("Prioridad (1=alta..5=baja): ", min: 1, max: 5);

        var t = p.AgregarTarea(nombre, inicio, dur, pri);

        Console.Write("¿Tiene dependencias? (s/n): ");
        if ((Console.ReadLine() ?? "n").Trim().ToLower() == "s")
        {
            if (p.Tareas.Count > 1)
            {
                Console.WriteLine("Seleccione las tareas de las que depende (separe por coma):");
                var otras = p.Tareas.Where(x => x.Id != t.Id).ToList();
                for (int i = 0; i < otras.Count; i++) Console.WriteLine($"{i + 1}. {otras[i].Nombre}");

                var sel = Console.ReadLine() ?? "";
                var partes = sel.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                foreach (var s in partes)
                {
                    if (int.TryParse(s, out int idx) && idx >= 1 && idx <= otras.Count)
                        t.DependeDe.Add(otras[idx - 1].Id);
                }
            }
        }

        Guardar();
        Console.WriteLine("✅ Tarea agregada.");
    }


    static void OpcionAsignarPersonal()
    {
        var p = SeleccionarProyecto();
        if (!p.Personal.Any())
        {
            Console.WriteLine("No hay personal. Vamos a agregar uno.");
            var per = CrearPersonalInteractivo();
            p.Personal.Add(per);
        }

        var tarea = SeleccionarTarea(p);
        Console.WriteLine("Personal disponible:");
        for (int i = 0; i < p.Personal.Count; i++) Console.WriteLine($"{i + 1}. {p.Personal[i].Nombre} ({p.Personal[i].Rol}) - RD$ {p.Personal[i].CostoHora}/h");
        Console.Write("Seleccione personal: ");
        int idxPer = int.Parse(Console.ReadLine() ?? "1");
        var rec = p.Personal[idxPer - 1];
        Console.Write("Horas a asignar: ");
        double horas = double.Parse(Console.ReadLine() ?? "0");

        p.AsignarPersonal(tarea.Id, rec.Id, horas);
        Guardar();
        Console.WriteLine("Personal asignado.");
    }

    static RecursoPersonal CrearPersonalInteractivo()
    {
        Console.Write("Nombre del colaborador: ");
        var n = Console.ReadLine() ?? "";
        Console.Write("Rol: ");
        var r = Console.ReadLine() ?? "";
        Console.Write("Costo por hora (RD$): ");
        decimal c = decimal.Parse(Console.ReadLine() ?? "0");
        return new RecursoPersonal { Nombre = n, Rol = r, CostoHora = c };
    }

    static Tarea SeleccionarTarea(Proyecto p)
    {
        if (!p.Tareas.Any()) throw new TareaInvalidaException("El proyecto no tiene tareas.");
        for (int i = 0; i < p.Tareas.Count; i++)
            Console.WriteLine($"{i + 1}. {p.Tareas[i].Nombre} (Inicio {p.Tareas[i].Inicio:yyyy-MM-dd}, {p.Tareas[i].DuracionDias}d)");
        Console.Write("Seleccione tarea: ");
        int idx = int.Parse(Console.ReadLine() ?? "1");
        return p.Tareas[idx - 1];
    }

    static void OpcionRegistrarAvance()
    {
        var p = SeleccionarProyecto();
        var t = SeleccionarTarea(p);
        Console.Write("Porcentaje de avance (0..100): ");
        double porc = double.Parse(Console.ReadLine() ?? "0");
        p.RegistrarAvance(t.Id, porc);
        Guardar();
        Console.WriteLine("Avance actualizado.");
    }

    static void OpcionCalcularPresupuesto()
    {
        var p = SeleccionarProyecto();
        Console.WriteLine("== Materiales actuales ==");
        foreach (var m in p.Materiales)
            Console.WriteLine($"- {m.Nombre}: {m.Cantidad} {m.Unidad} x RD$ {m.CostoUnitario} = RD$ {m.CostoTotal}");

        Console.Write("¿Agregar material ahora? (s/n): ");
        if ((Console.ReadLine() ?? "n").Trim().ToLower() == "s")
        {
            Console.Write("Nombre material: ");
            var n = Console.ReadLine() ?? "";
            Console.Write("Unidad (ej. m2, und): ");
            var u = Console.ReadLine() ?? "und";
            Console.Write("Cantidad: ");
            decimal cant = decimal.Parse(Console.ReadLine() ?? "0");
            Console.Write("Costo unitario (RD$): ");
            decimal cu = decimal.Parse(Console.ReadLine() ?? "0");
            p.Materiales.Add(new RecursoMaterial { Nombre = n, Unidad = u, Cantidad = cant, CostoUnitario = cu });
        }

        var total = p.CalcularPresupuesto();
        Guardar();
        Console.WriteLine($"Presupuesto estimado del proyecto: RD$ {total:n2}");
    }

    static void OpcionVerCronograma()
    {
        var p = SeleccionarProyecto();
        Console.WriteLine("== Cronograma (ordenado por fecha y prioridad) ==");
        foreach (var t in p.CronogramaOrdenado())
            Console.WriteLine($"{t.Inicio:yyyy-MM-dd} → {t.Fin:yyyy-MM-dd} | {t.Nombre} | Prio {t.Prioridad} | {t.PorcentajeAvance}%");

        var ruta = p.RutaCritica();
        if (ruta.Any())
        {
            Console.WriteLine("\n== Ruta crítica (simplificada) ==");
            Console.WriteLine(string.Join(" -> ", ruta.Select(t => t.Nombre)));
            var fin = ruta.Last().Fin;
            Console.WriteLine($"Fin del proyecto (estimado): {fin:yyyy-MM-dd}");
        }
        else
        {
            Console.WriteLine("\n(No se pudo determinar ruta crítica. Verifique dependencias y duraciones.)");
        }
    }

    static void OpcionMaterialesUtilizados()
    {
        var p = SeleccionarProyecto();
        if (!p.Materiales.Any()) { Console.WriteLine("No hay materiales registrados."); return; }
        Console.WriteLine("== Materiales utilizados ==");
        foreach (var m in p.Materiales.OrderByDescending(x => x.CostoTotal))
            Console.WriteLine($"{m.Nombre}: {m.Cantidad} {m.Unidad} x RD$ {m.CostoUnitario} = RD$ {m.CostoTotal:n2}");
        var total = p.Materiales.Sum(m => m.CostoTotal);
        Console.WriteLine($"TOTAL MATERIALES: RD$ {total:n2}");
    }

    static void OpcionReporteProyecto()
    {
        var p = SeleccionarProyecto();
        Console.WriteLine($"--- Reporte del Proyecto \"{p.Nombre}\" ---");
        Console.WriteLine($"Cliente: {p.Cliente}");
        Console.WriteLine($"Inicio: {p.FechaInicio:yyyy-MM-dd}");
        Console.WriteLine($"Fin Compromiso: {(p.FechaFinCompromiso?.ToString("yyyy-MM-dd") ?? "N/D")}");
        Console.WriteLine($"\nTareas ({p.Tareas.Count}):");
        foreach (var t in p.Tareas.OrderBy(t => t.Inicio))
        {
            Console.WriteLine($"  - {t.Nombre} | {t.Inicio:yyyy-MM-dd} → {t.Fin:yyyy-MM-dd} | Dur {t.DuracionDias}d | Avance {t.PorcentajeAvance}%");
        }
        Console.WriteLine($"\nPersonal ({p.Personal.Count}):");
        foreach (var per in p.Personal) Console.WriteLine($"  - {per.Nombre} ({per.Rol}) RD$ {per.CostoHora}/h");
        Console.WriteLine($"\nMateriales ({p.Materiales.Count}):");
        foreach (var m in p.Materiales) Console.WriteLine($"  - {m.Nombre}: {m.Cantidad} {m.Unidad} x RD$ {m.CostoUnitario} = RD$ {m.CostoTotal:n2}");
        Console.WriteLine($"\nPresupuesto total estimado: RD$ {p.CalcularPresupuesto():n2}");

        Guardar();
        Console.WriteLine($"\n[Guardado] JSON: {jsonPath}");
        Console.WriteLine($"[Guardado] XML:  {xmlPath}");
    }

    static void OpcionSalir()
    {
        Guardar();
        Console.WriteLine("¡Hasta luego!");
    }

    static void Guardar()
    {
        try
        {
            Persistencia.GuardarJson(jsonPath, _proyectos);
            Persistencia.GuardarXml(xmlPath, _proyectos);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[WARN] No se pudo guardar datos: {ex.Message}");
        }
    }
}
