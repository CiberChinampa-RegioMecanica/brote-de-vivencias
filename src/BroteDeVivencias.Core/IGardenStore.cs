namespace BroteDeVivencias.Core;

public interface IGardenStore
{
    IReadOnlyList<HabitRecord> Cargar();
    void Guardar(HabitRecord registro);
    void Eliminar(Guid habitoId);

    /// <summary>Borra los contadores que cuelgan de ese árbol (claves que contienen su id). No toca los de categoría ni los logros ganados.</summary>
    void EliminarEstadisticasDe(Guid habitoId);

    /// <summary>Contadores que alimentan los logros (clave → valor).</summary>
    IReadOnlyDictionary<string, int> Estadisticas();
    void GuardarEstadisticas(IReadOnlyDictionary<string, int> cambios);

    IReadOnlyList<NivelLogro> NivelesLogro();
    void AgregarNivel(NivelLogro nivel);

    /// <summary>Datos opcionales del usuario (nunca nulo: vacío si no hay nada).</summary>
    Perfil Perfil();
    void GuardarPerfil(Perfil perfil);

    IReadOnlyList<Jardinero> Jardineros();
    void GuardarJardinero(Jardinero jardinero);
    void EliminarJardinero(Guid id);

    /// <summary>Entradas del blog botánico (una por día), de la más vieja a la más nueva.</summary>
    IReadOnlyList<EntradaDiario> Diario();
    void GuardarEntrada(EntradaDiario entrada);
    void EliminarEntrada(DateOnly dia);

    /// <summary>Versiones anteriores de un día (la más reciente primero). Se guardan al editar un día ya escrito.</summary>
    IReadOnlyList<VersionDiario> HistorialDiario(DateOnly dia);
    void ArchivarVersion(EntradaDiario anterior, DateTimeOffset momento);

    /// <summary>Ejecuta varios cambios como uno solo: o se guardan todos o ninguno.</summary>
    void EnTransaccion(Action accion) => accion();
}
