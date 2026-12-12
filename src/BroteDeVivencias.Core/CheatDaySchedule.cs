namespace BroteDeVivencias.Core;

/// <summary>
/// Calendario semanal de cheat days. Solo hábitos Moderable, 1-2 días fijos.
/// La plantilla se reutiliza sola cada semana; se edita los sábados.
/// </summary>
public static class CheatDaySchedule
{
    public const int MaxDiasPorSemana = 2;

    public static bool EsDiaDeCheat(Habit habito, DateOnly dia) =>
        habito.Tipo == HabitType.Moderable && PlantillaVigente(habito, dia).Contains(dia.DayOfWeek);

    /// <summary>
    /// Plantilla que rige en una fecha. Una edición del sábado aplica desde el domingo,
    /// para que no se pueda convertir "hoy" (ni días pasados) en día libre.
    /// </summary>
    public static IReadOnlyList<DayOfWeek> PlantillaVigente(Habit habito, DateOnly dia) =>
        habito.CambioDeCheatDesde is { } desde && dia < desde ? habito.DiasDeCheatAnteriores : habito.DiasDeCheat;

    public static void Validar(Habit habito)
    {
        if (habito.Tipo == HabitType.AbstinenciaTotal && habito.DiasDeCheat.Count > 0)
            throw new ArgumentException("Los hábitos de abstinencia total no tienen cheat days.");
        if (habito.DiasDeCheat.Count > MaxDiasPorSemana)
            throw new ArgumentException($"Máximo {MaxDiasPorSemana} cheat days por semana.");
        if (habito.DiasDeCheat.Distinct().Count() != habito.DiasDeCheat.Count)
            throw new ArgumentException("Días de cheat repetidos.");
    }

    /// <summary>El calendario se edita cada sábado (o al crear el hábito).</summary>
    public static bool PuedeEditar(DateOnly hoy) => hoy.DayOfWeek == DayOfWeek.Saturday;
}
