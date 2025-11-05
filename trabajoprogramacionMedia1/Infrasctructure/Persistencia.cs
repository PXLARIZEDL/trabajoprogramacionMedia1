using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Xml.Serialization;
using trabajoprogramacionMedia1.Domain.Entities;

namespace trabajoprogramacionMedia1.Infrastructure;

public static class Persistencia
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public static void GuardarJson(string ruta, List<Proyecto> proyectos)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
        var json = JsonSerializer.Serialize(proyectos, _jsonOptions);
        File.WriteAllText(ruta, json);
    }

    public static List<Proyecto> CargarJson(string ruta)
    {
        if (!File.Exists(ruta)) return new List<Proyecto>();
        var json = File.ReadAllText(ruta);
        return JsonSerializer.Deserialize<List<Proyecto>>(json, _jsonOptions) ?? new List<Proyecto>();
    }

    public static void GuardarXml(string ruta, List<Proyecto> proyectos)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
        var ser = new XmlSerializer(typeof(List<Proyecto>));
        using var fs = File.Create(ruta);
        ser.Serialize(fs, proyectos);
    }

    public static List<Proyecto> CargarXml(string ruta)
    {
        if (!File.Exists(ruta)) return new List<Proyecto>();
        var ser = new XmlSerializer(typeof(List<Proyecto>));
        using var fs = File.OpenRead(ruta);
        return (List<Proyecto>)ser.Deserialize(fs)!;
    }
}
