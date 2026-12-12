namespace BroteDeVivencias.Core.Tests;

using BroteDeVivencias.Core;

/// <summary>Almacén en memoria para las pruebas.</summary>
public sealed class InMemoryGardenStore : IGardenStore
{
    private readonly Dictionary<Guid, HabitRecord> _habitos = [];
    private readonly Dictionary<string, int> _stats = [];
    private readonly List<NivelLogro> _niveles = [];
    private readonly Dictionary<Guid, Jardinero> _jardineros = [];
    private readonly SortedDictionary<DateOnly, EntradaDiario> _diario = [];
    private Perfil _perfil = new();

    public IReadOnlyList<HabitRecord> Cargar() => [.. _habitos.Values.OrderBy(r => r.Orden)];
    public void Guardar(HabitRecord registro) => _habitos[registro.Habito.Id] = registro;
    public void Eliminar(Guid habitoId) => _habitos.Remove(habitoId);
    public void EliminarEstadisticasDe(Guid habitoId)
    {
        foreach (var k in _stats.Keys.Where(k => k.Contains(habitoId.ToString())).ToList()) _stats.Remove(k);
    }
    public IReadOnlyDictionary<string, int> Estadisticas() => new Dictionary<string, int>(_stats);

    public void GuardarEstadisticas(IReadOnlyDictionary<string, int> cambios)
    {
        foreach (var (k, v) in cambios) _stats[k] = v;
    }

    public IReadOnlyList<NivelLogro> NivelesLogro() => [.. _niveles];
    public void AgregarNivel(NivelLogro nivel) => _niveles.Add(nivel);
    public Perfil Perfil() => _perfil;
    public void GuardarPerfil(Perfil perfil) => _perfil = perfil;
    public IReadOnlyList<Jardinero> Jardineros() => [.. _jardineros.Values];
    public void GuardarJardinero(Jardinero jardinero) => _jardineros[jardinero.Id] = jardinero;
    public void EliminarJardinero(Guid id) => _jardineros.Remove(id);
    public IReadOnlyList<EntradaDiario> Diario() => [.. _diario.Values];
    public void GuardarEntrada(EntradaDiario entrada) => _diario[entrada.Dia] = entrada;
    public void EliminarEntrada(DateOnly dia) { _diario.Remove(dia); _historial.RemoveAll(v => v.Entrada.Dia == dia); }
    private readonly List<VersionDiario> _historial = [];
    public IReadOnlyList<VersionDiario> HistorialDiario(DateOnly dia) =>
        [.. _historial.Where(v => v.Entrada.Dia == dia).OrderByDescending(v => v.Momento)];
    public void ArchivarVersion(EntradaDiario anterior, DateTimeOffset momento) => _historial.Add(new(momento, anterior));
}
