using System.Globalization;

namespace BroteDeVivencias.Core;

/// <summary>
/// A qué hora del día avisa la app (minutos desde medianoche, 0–1439). <c>null</c> = ese aviso está apagado.
/// La mañana trae las novedades y los días libres; la tarde, el recordatorio del check-in.
/// </summary>
public readonly record struct HorarioDeAvisos(int? Manana, int? Tarde)
{
    public const int MinutosPorDia = 24 * 60;
    public static HorarioDeAvisos Predeterminado => new(9 * 60, 20 * 60);

    public static bool EsValido(int minutos) => minutos is >= 0 and < MinutosPorDia;

    /// <summary>Texto guardado: «540,1200»; «-» cuando está apagado.</summary>
    public string Serializar() => $"{Texto(Manana)},{Texto(Tarde)}";

    /// <summary>Lo guardado se trata como no confiable: cualquier cosa rara vuelve a los valores de siempre.</summary>
    public static HorarioDeAvisos Leer(string? texto)
    {
        var partes = (texto ?? "").Split(',');
        if (partes.Length != 2 || !TryLeer(partes[0], out var manana) || !TryLeer(partes[1], out var tarde))
            return Predeterminado;
        return new HorarioDeAvisos(manana, tarde);
    }

    private static string Texto(int? m) => m is { } x && EsValido(x) ? x.ToString(CultureInfo.InvariantCulture) : "-";

    private static bool TryLeer(string parte, out int? minutos)
    {
        minutos = null;
        if (parte == "-") return true;
        if (!int.TryParse(parte, NumberStyles.None, CultureInfo.InvariantCulture, out int m) || !EsValido(m)) return false;
        minutos = m;
        return true;
    }
}
