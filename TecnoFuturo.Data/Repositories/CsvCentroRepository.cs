using TecnoFuturo.Core.Entities;
using TecnoFuturo.Core.Repositories;

namespace TecnoFuturo.Data;

public class CsvCentroRepository : ICentroRepository
{
    
    private readonly string _filePath = "centros.csv";
    private readonly Dictionary<int, Centro> _centros = new();
    
    public CsvCentroRepository()
    {
        Cargar();
    }

    private void Cargar()
    {
        if (!File.Exists(_filePath)) return;
        
        var lineas =  File.ReadAllLines(_filePath);
        
        _centros.Clear();

        foreach (var p in lineas)
        {
            if (string.IsNullOrWhiteSpace(p)) continue;
            
            var partes = p.Split(';');

            var centro = new Centro()
            {
                Nombre = partes[0],
                CentroId = int.Parse(partes[1]),
                Direccion = partes[2],
                Telefono = partes[3]
            };
            _centros[centro.CentroId] = centro;
        }
    }

    private void Guardar()
    {
        var lineas = _centros.Values.Select(x => $"{x.Nombre};{x.CentroId};{x.Direccion};{x.Telefono}").ToArray();
        
        File.WriteAllLines(_filePath, lineas);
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
        if (_centros.ContainsKey(centro.CentroId)) throw new Exception("El centro ya existe");

        _centros[centro.CentroId] = centro;
        Guardar();

        return centro;
    }

    public Centro ModificarCentro(Centro centro)
    {
        if (!_centros.ContainsKey(centro.CentroId)) throw new Exception("El centro no existe");

        _centros[centro.CentroId] = centro;
        Guardar();

        return centro;
    }

    public bool BorrarCentro(int id)
    {
        var eliminado = _centros.Remove(id);

        if (eliminado) Guardar();
        

        return eliminado;
    }
}