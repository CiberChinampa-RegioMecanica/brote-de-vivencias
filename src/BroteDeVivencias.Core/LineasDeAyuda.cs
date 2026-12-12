namespace BroteDeVivencias.Core;

/// <summary>Números de ayuda (México). Los textos y el marcador los toman de aquí.</summary>
public static class LineasDeAyuda
{
    public const string Emergencias = "911";

    /// <summary>Línea de la Vida: orientación en salud mental y adicciones, gratis, 24 h.</summary>
    public const string LineaDeLaVida = "800 911 2000";

    /// <summary>Aviso que se muestra en la bienvenida y en Privacidad (Créditos tiene su propia nota).</summary>
    public const string AvisoProfesional =
        "Esta app es un apoyo personal: no diagnostica, no trata y no sustituye a un médico, psicólogo ni a un programa de ayuda profesional. " +
        "Si dejar un hábito te causa malestar fuerte, habla con un profesional. Línea de la Vida (gratis, 24 h): " + LineaDeLaVida + ". Urgencias: " + Emergencias + ".";
}
