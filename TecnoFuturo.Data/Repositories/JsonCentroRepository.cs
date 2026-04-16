using System.Text.Json;
using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class JsonCentroRepository : ICentroRepository
{
    private readonly string _filePath = "centros.json";
    private readonly Dictionary<int, Centro> _centros = new();

    public JsonCentroRepository()
    {
        Cargar();
    }

    private void Cargar()
    {
        try
        {
            if (!File.Exists(_filePath)) return;

            var json = File.ReadAllText(_filePath);
            var lista = JsonSerializer.Deserialize<List<Centro>>(json);

            if (lista == null) return;

            _centros.Clear();
            foreach (var p in lista)
            {
                _centros[p.CentroId] = p;
            }
        }
        catch
        {
            
        }
    }

    private void Guardar()
    {
        try
        {
            var lista = _centros.Values.ToList();

            var json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        catch
        {
            
        }
    }


    public IReadOnlyList<Centro> ObtenerCentros()
    {
        return _centros.Values.ToList();
    }

    public Centro? ObtenerCentroPorId(int id)
    {
        return _centros.GetValueOrDefault(id);
    }

    public Centro InsertarCentro(Centro centro)
    {
        
        if (_centros.ContainsKey(centro.CentroId)) throw new Exception("el centro ya existe");
        _centros[centro.CentroId] = centro;
        Guardar();
        return centro;
    }

    public Centro ModificarCentro(Centro centro)
    {
        if (!_centros.ContainsKey(centro.CentroId)) throw new Exception("el centro no existe");
        _centros[centro.CentroId] = centro;
        Guardar();
        return centro;
    }

    public bool BorrarCentro(int id)
    {
        var borrar = _centros.Remove(id);
        if (borrar) Guardar();
        return borrar;
    }
}