namespace BroteDeVivencias.Core;

/// <summary>
/// Una fuente que respalda algo que dice la app (un tiempo, un umbral, un aviso). Solo instituciones públicas o
/// de salud de reputación internacional y revistas con revisión de pares: nada de blogs, noticias ni páginas editadas por IA.
/// </summary>
public sealed record Fuente(string Tema, string Institucion, string Titulo, string Url, string Respalda)
{
    public Uri Enlace => new(Url);
}

public static class CatalogoFuentes
{
    /// <summary>Dominios institucionales permitidos. Una fuente nueva con otro dominio no entra sin decidirlo aquí.</summary>
    public static IReadOnlyList<string> DominiosConfiables { get; } =
    [
        "nih.gov", "cancer.gov", "smokefree.gov", "who.int", "fda.gov", "samhsa.gov", "nhs.uk", "gob.mx", "doi.org",
    ];

    public static bool EsConfiable(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var u) && u.Scheme == Uri.UriSchemeHttps
        && DominiosConfiables.Any(d => u.Host == d || u.Host.EndsWith("." + d, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Cada enlace se abrió y se leyó el 2026-12-11 contra lo que la app afirma. Si la app cambia un número,
    /// hay que cambiar o quitar la fuente. Revisar de nuevo antes de cada publicación.
    /// </summary>
    public static IReadOnlyList<Fuente> Todas { get; } =
    [
        new("Cómo se mide la recuperación", "NIH / NLM (PMC), grupo de trabajo DSM-5", "DSM-5 Criteria for Substance Use Disorders: Recommendations and Rationale", "https://pmc.ncbi.nlm.nih.gov/articles/PMC3767415/", "Remisión temprana (3 a menos de 12 meses) y sostenida (12 meses o más)."),
        new("Cómo se mide la recuperación", "NIAAA (NIH)", "NIAAA Recovery Research Definitions", "https://www.niaaa.nih.gov/research/niaaa-recovery-from-alcohol-use-disorder/definitions", "Fases de recuperación del alcohol: inicial, temprana, sostenida y estable."),
        new("Cómo se mide la recuperación", "NIAAA (NIH)", "Support Recovery: It's a Marathon, Not a Sprint", "https://www.niaaa.nih.gov/health-professionals-communities/core-resource-on-alcohol/support-recovery-its-marathon-not-sprint", "La mejoría es desigual y lleva meses."),
        new("Alcohol y abstinencia", "NIH / NLM (PMC)", "Alcohol withdrawal syndrome: mechanisms, manifestations, and management", "https://pmc.ncbi.nlm.nih.gov/articles/PMC6084325/", "Las convulsiones aparecen dentro de las 48 h tras dejar un consumo prolongado y el delirium tremens es otra complicación grave; cita también la escala CIWA-Ar, que la app no usa para dar puntajes."),
        new("Benzodiacepinas y sedantes", "FDA (EE. UU.)", "FDA requiring Boxed Warning updated to improve safe use of benzodiazepine drug class", "https://www.fda.gov/drugs/fda-drug-safety-podcasts/fda-requiring-boxed-warning-updated-improve-safe-use-benzodiazepine-drug-class", "Suspender de golpe una benzodiacepina puede causar convulsiones que ponen en riesgo la vida."),
        new("Benzodiacepinas y sedantes", "FDA (EE. UU.)", "Drug Safety Communication: FDA requiring Boxed Warning updated to improve safe use of benzodiazepine drug class", "https://www.fda.gov/media/142368/download", "En algunos pacientes los síntomas de abstinencia duraron muchos meses."),
        new("Nicotina y vapeo", "NCI (NIH)", "Tips for Coping with Nicotine Withdrawal and Triggers", "https://www.cancer.gov/about-cancer/causes-prevention/risk/tobacco/withdrawal-fact-sheet", "Los síntomas son más fuertes en la primera semana, con pico en los primeros 3 días."),
        new("Nicotina y vapeo", "NHS (Reino Unido)", "Managing nicotine withdrawal symptoms", "https://www.nhs.uk/better-health/quit-smoking/staying-smoke-free/managing-nicotine-withdrawal-symptoms/", "Los síntomas duran unas 3 a 4 semanas, a veces más."),
        new("Nicotina y vapeo", "Smokefree.gov (NCI / HHS)", "Nicotine Withdrawal", "https://smokefree.gov/challenges-when-quitting/withdrawal", "Lo peor de la abstinencia suele durar menos de 2 semanas."),
        new("Nicotina y vapeo", "Smokefree.gov (NCI / HHS)", "Nicotine Withdrawal and Vaping", "https://smokefree.gov/quit-vaping-resources/nicotine-withdrawal-vaping", "Síntomas de abstinencia al dejar el vapeo."),
        new("Nicotina y vapeo", "NIH / NLM (PMC)", "Confirmatory Factor Analysis of the Minnesota Nicotine Withdrawal Scale", "https://pmc.ncbi.nlm.nih.gov/articles/PMC2527730/", "Referencia de la escala de Minnesota (MNWS) que inspira las preguntas del diario."),
        new("Juego", "NIH / NLM (PMC)", "Five-year follow-up on a sample of gamblers: predictive factors of relapse", "https://pmc.ncbi.nlm.nih.gov/articles/PMC8969856/", "En esta cohorte, quienes recayeron lo hicieron en promedio 1.4 años después de su primera recuperación."),
        new("Pornografía y conducta sexual compulsiva", "Organización Mundial de la Salud", "Clinical descriptions and diagnostic requirements for ICD-11 mental, behavioural and neurodevelopmental disorders", "https://www.who.int/publications/i/item/9789240077263", "El trastorno de comportamiento sexual compulsivo está en la CIE-11."),
        new("Pornografía y conducta sexual compulsiva", "NIH / NLM (PMC), World Psychiatry", "Compulsive sexual behaviour disorder in the ICD-11", "https://pmc.ncbi.nlm.nih.gov/articles/PMC5775124/", "Resume la inclusión de este trastorno en la CIE-11."),
        new("Pornografía y conducta sexual compulsiva", "NIH / NLM (PMC), Sexual Medicine Reviews", "Assessment and treatment of compulsive sexual behavior disorder: a sexual medicine perspective", "https://pmc.ncbi.nlm.nih.gov/articles/PMC11214846/", "La terapia cognitivo-conductual es el componente de tratamiento más usado en los estudios revisados."),
        new("Cafeína", "NLM (PubMed), Psychopharmacology 2004", "A critical review of caffeine withdrawal: empirical validation of symptoms and signs, incidence, severity, and associated features", "https://pubmed.ncbi.nlm.nih.gov/15448977/", "Inicio a las 12–24 h, pico a las 20–51 h, duración de 2 a 9 días."),
        new("Azúcar y sal", "Organización Mundial de la Salud", "Healthy diet (hoja informativa)", "https://www.who.int/news-room/fact-sheets/detail/healthy-diet", "Los azúcares libres deben ser menos del 10 % de la energía diaria (unos 50 g con 2000 kcal)."),
        new("Azúcar y sal", "Organización Mundial de la Salud", "Sodium reduction", "https://www.who.int/news-room/fact-sheets/detail/sodium-reduction", "Menos de 5 g de sal (2000 mg de sodio) al día en adultos."),
        new("Azúcar y sal", "NIH / NLM (PMC), Current Nutrition Reports", "Shifting human salty taste preference: Potential opportunities and challenges in reducing dietary salt intake of Americans", "https://pmc.ncbi.nlm.nih.gov/articles/PMC4593321/", "El gusto por la sal puede adaptarse cuando la reducción es gradual."),
        new("Cómo se forma un hábito", "Wiley, European Journal of Social Psychology (Lally et al., 2010)", "How are habits formed: Modelling habit formation in the real world", "https://doi.org/10.1002/ejsp.674", "Estudio original de formación de hábitos."),
        new("Cómo se forma un hábito", "NIH / NLM (PMC)", "Time to Form a Habit: A Systematic Review and Meta-Analysis of Health Behaviour Habit Formation and Its Determinants", "https://pmc.ncbi.nlm.nih.gov/articles/PMC11641623/", "Mediana de 66 días (rango 18 a 254) hasta que el hábito se vuelve automático."),
        new("Recaídas y cambio", "SAMHSA (HHS)", "TIP 35: Enhancing Motivation for Change in Substance Use Disorder Treatment", "https://www.samhsa.gov/resource/ebp/tip-35-enhancing-motivation-change-substance-use-disorder-treatment", "Modelo de etapas del cambio: la recaída es parte del camino, no un fracaso."),
        new("Recaídas y cambio", "NIDA (NIH)", "Drugs, Brains, and Behavior: The Science of Addiction — Treatment and Recovery", "https://nida.nih.gov/publications/drugs-brains-behavior-science-addiction/treatment-recovery", "Una recaída no significa que el tratamiento falló."),
        new("Recaídas y cambio", "NIH / NLM (PMC), Alcohol Research & Health", "Relapse Prevention: An Overview of Marlatt's Cognitive-Behavioral Model", "https://pmc.ncbi.nlm.nih.gov/articles/PMC6760427/", "El efecto de violación de la abstinencia (vivir un desliz como un fracaso total) es uno de los determinantes de la recaída."),
        new("Diario y autorregistro", "NIH / NLM (PMC)", "Efficacy of Cognitive Behavioral Therapy for Alcohol and Other Drug Use Disorders: Is a One-Size-Fits-All Approach Appropriate?", "https://pmc.ncbi.nlm.nih.gov/articles/PMC9948631/", "La terapia cognitivo-conductual usa el autorregistro de situaciones, pensamientos y detonantes."),
        new("Opioides y sustancias", "NIDA (NIH)", "Clinical Opiate Withdrawal Scale (COWS)", "https://nida.nih.gov/sites/default/files/ClinicalOpiateWithdrawalScale.pdf", "Referencia de la escala COWS (la aplica un profesional); la app no da puntajes."),
        new("Ayuda en México", "Secretaría de Salud / CONASAMA", "La Línea de la Vida, te escucha", "https://www.gob.mx/conasama/articulos/linea-de-la-vida-800-911-2000", "Línea de la Vida 800 911 2000: gratuita, 24 horas, salud mental y adicciones."),
        new("Ayuda en México", "Gobierno de México", "911", "https://www.gob.mx/911", "Número único de emergencias en México."),
    ];
}
