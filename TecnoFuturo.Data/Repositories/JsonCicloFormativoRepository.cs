using System.Text.Json;
using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class JsonCicloFormativoRepository : ICicloFormativoRepository
{
    
    private readonly string _filePath = "CicloFormativo.json";
    private readonly Dictionary<string, CicloFormativo> _ciclosFormativos = new();
    

    public JsonCicloFormativoRepository()
    {
        Cargar();
    }
    
    private void Cargar()
    {
        try
        {
            if (!File.Exists(_filePath)) return;

            var json = File.ReadAllText(_filePath);
            var lista = JsonSerializer.Deserialize<List<CicloFormativo>>(json);

            if (lista == null) return;

            _ciclosFormativos.Clear();
            foreach (var p in lista)
            {
                _ciclosFormativos[p.CicloFormativoId] = p;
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
            var lista = _ciclosFormativos.Values.ToList();

            var json = JsonSerializer.Serialize(lista, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
        catch
        {
            
        }
    }
    
    public IReadOnlyList<CicloFormativo> ObtenerCiclosFormativos()
    {
        return _ciclosFormativos.Values.ToList();
    }

    public IReadOnlyList<CicloFormativo> ObtenerCiclosFormativosPorCentro(int centroId)
    {
        return _ciclosFormativos.Values.Where(c => c.CentroId == centroId).ToList();
    }

    public CicloFormativo? ObtenerCicloFormativoPorId(string id)
    {
        return _ciclosFormativos.GetValueOrDefault(id);
    }

    public CicloFormativo InsertarCicloFormativo(CicloFormativo cicloFormativo)
    {
        if (_ciclosFormativos.ContainsKey(cicloFormativo.CicloFormativoId)) throw new Exception("el ciclo ya existe");
        _ciclosFormativos[cicloFormativo.CicloFormativoId] = cicloFormativo;
        Guardar();
        return cicloFormativo;
    }

    public CicloFormativo ModificarCicloFormativo(CicloFormativo cicloFormativo)
    {
        if (!_ciclosFormativos.ContainsKey(cicloFormativo.CicloFormativoId)) throw new Exception("el ciclo no existe");
        _ciclosFormativos[cicloFormativo.CicloFormativoId] = cicloFormativo;
        Guardar();
        return cicloFormativo;
    }

    public bool BorrarCicloFormativo(string id)
    {
        var borrar = _ciclosFormativos.Remove(id);
        if (borrar) Guardar();
        return borrar;
    }
}