using TecnoFuturo.Core;
using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class CsvCicloFormativoRepository : ICicloFormativoRepository
{
    
    private readonly string _filePath = "CicloFormativo.csv";
    private readonly Dictionary<string, CicloFormativo> _ciclosFormativos = new();
    
    public CsvCicloFormativoRepository()
    {
        Cargar();
    }

    private void Cargar()
    {
        if (!File.Exists(_filePath)) return;
        
        var lineas =  File.ReadAllLines(_filePath);
        
        _ciclosFormativos.Clear();

        foreach (var p in lineas)
        {
            if (string.IsNullOrWhiteSpace(p)) continue;
            
            var partes = p.Split(';');

            var cicloFormativo = new CicloFormativo()
            {
                CicloFormativoId = partes[0],
                Nombre = partes[1],
                Turno = (Turno)int.Parse(partes[2])
                
            };
            _ciclosFormativos[cicloFormativo.CicloFormativoId] = cicloFormativo;
        }
    }

    private void Guardar()
    {
        var lineas = _ciclosFormativos.Values.Select(x => $"{x.CentroId};{x.Nombre};{x.Turno}").ToArray();
        
        File.WriteAllLines(_filePath, lineas);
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
        if (_ciclosFormativos.ContainsKey(cicloFormativo.CicloFormativoId)) throw new Exception("El ciclo ya existe");

        _ciclosFormativos[cicloFormativo.CicloFormativoId] = cicloFormativo;
        Guardar();

        return cicloFormativo;
    }

    public CicloFormativo ModificarCicloFormativo(CicloFormativo cicloFormativo)
    {
        if (!_ciclosFormativos.ContainsKey(cicloFormativo.CicloFormativoId)) throw new Exception("El ciclo no existe");

        _ciclosFormativos[cicloFormativo.CicloFormativoId] = cicloFormativo;
        Guardar();

        return cicloFormativo;
    }

    public bool BorrarCicloFormativo(string id)
    {
        var eliminado = _ciclosFormativos.Remove(id);

        if (eliminado)
            Guardar();

        return eliminado;
    }
}