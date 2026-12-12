namespace BroteDeVivencias.App;

/// <summary>Navegación a prueba de doble toque, para toda la app.</summary>
public static class Navegar
{
    private static bool _enCurso;

    /// <summary>Abre una página una sola vez aunque el toque llegue doble, y solo si <paramref name="desde"/> está arriba.</summary>
    public static async Task UnaVez(this Page desde, Func<Page> crear)
    {
        if (_enCurso || desde.Navigation.NavigationStack.LastOrDefault() != desde) return;
        _enCurso = true;
        try { await desde.Navigation.PushAsync(crear()); }
        finally { _enCurso = false; }
    }

    /// <summary>Verifica al dueño y, si pasa, abre la página (la verificación concurrente ya se comparte en Seguridad).</summary>
    public static async Task Verificado(this Page desde, string titulo, Func<Page> crear, Core.Seguro? seccion = null)
    {
        if (_enCurso) return;
        bool ok = seccion is { } s
            ? await Seguridad.EntrarAsync(desde, s, titulo)
            : await Seguridad.VerificarAsync(desde, titulo);
        if (ok) await desde.UnaVez(crear);
    }
}

/// <summary>
/// Una sola red para los manejadores <c>async void</c>: una excepción que se escapa de uno cierra la app.
/// Los mensajes de las reglas del jardín (argumento u operación inválidos) ya están escritos para el usuario;
/// cualquier otro error (base de datos, almacén seguro) se muestra genérico y no tumba la app.
/// </summary>
public static class Guardia
{
    public static async void Correr(this Page pagina, Func<Task> accion)
    {
        try { await accion(); }
        catch (Exception ex)
        {
            string texto = ex is ArgumentException or InvalidOperationException ? ex.Message : "Algo salió mal. Intenta de nuevo.";
            try { await pagina.DisplayAlertAsync("No se pudo", texto, "Entendido"); }
            catch (Exception) { /* la página ya no está: no hay a quién avisar */ }
        }
    }
}
