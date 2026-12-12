using Android.App;
using Android.Content;
using Android.Hardware.Biometrics;
using Android.OS;
using Java.Lang;

namespace BroteDeVivencias.App;

/// <summary>
/// Pide el bloqueo del teléfono (huella, PIN o patrón). Usa el mismo bloqueo del celular:
/// no hay otra contraseña que recordar ni nada que guardar. Solo biometría fuerte (clase 3)
/// o la credencial del dispositivo: un desbloqueo facial 2D no basta (en Android 10 se confía en que el sistema aplica lo mismo con SetDeviceCredentialAllowed; no se ha probado ahí).
/// </summary>
public static class Bloqueo
{
    public enum Resultado { Abierto, Cancelado, SinBloqueo }

    /// <summary>
    /// Cuándo fue la última verificación exitosa. La pantalla de PIN del sistema manda la app al
    /// fondo: si el usuario se verificó mientras tanto, volver no cuenta como haber salido.
    /// </summary>
    public static long UltimoExito { get; private set; } = long.MinValue;

    /// <summary>
    /// Milisegundos desde el arranque del equipo (cuenta también el sueño). Los tiempos de gracia del candado se miden
    /// con esto y no con la hora del teléfono, que se puede atrasar para que una sección con llave no se cierre.
    /// </summary>
    public static long Ahora => SystemClock.ElapsedRealtime();

    public static bool TelefonoTieneBloqueo =>
        Platform.CurrentActivity?.GetSystemService(Context.KeyguardService) is KeyguardManager kg && kg.IsDeviceSecure;

    public static async Task<Resultado> PedirAsync(string titulo, string subtitulo)
    {
        var r = await Pedir(titulo, subtitulo);
        if (r == Resultado.Abierto) UltimoExito = Ahora;
        return r;
    }

    private static Task<Resultado> Pedir(string titulo, string subtitulo)
    {
        var actividad = Platform.CurrentActivity;
        if (actividad is null) return Task.FromResult(Resultado.Cancelado);

        // La app pide Android 10 o más (minSdk 29): este diálogo siempre ofrece PIN/patrón del teléfono.
        if (actividad.GetSystemService(Context.KeyguardService) is not KeyguardManager kg || !kg.IsDeviceSecure)
            return Task.FromResult(Resultado.SinBloqueo);

        var tcs = new TaskCompletionSource<Resultado>();
        var builder = new BiometricPrompt.Builder(actividad)
            .SetTitle(titulo)
            .SetSubtitle(subtitulo);
        if (OperatingSystem.IsAndroidVersionAtLeast(30))
            builder.SetAllowedAuthenticators((int)(BiometricManagerAuthenticators.BiometricStrong | BiometricManagerAuthenticators.DeviceCredential));
        else
#pragma warning disable CA1422 // obsoleto en 30+, pero es la forma correcta en Android 10
            builder.SetDeviceCredentialAllowed(true);
#pragma warning restore CA1422
        var senal = new CancellationSignal();
        try
        {
            builder.Build().Authenticate(senal, actividad.MainExecutor!, new Callback(tcs));
            // Si el sistema descarta el diálogo sin avisar, la verificación no se queda colgada para siempre.
            // El temporizador se detiene en cuanto el diálogo termina, para no dejar nada vivo cinco minutos.
            var limite = new CancellationTokenSource();
            _ = Task.Delay(TimeSpan.FromMinutes(5), limite.Token).ContinueWith(t =>
            {
                if (t.IsCanceled) return;
                senal.Cancel();
                tcs.TrySetResult(Resultado.Cancelado);
            }, TaskScheduler.Default);
            _ = tcs.Task.ContinueWith(_ => { limite.Cancel(); limite.Dispose(); }, TaskScheduler.Default);
        }
        catch (Java.Lang.Exception ex)
        {
            // Si el sistema no deja pedir el bloqueo, el estante se queda cerrado (nunca se abre sin permiso).
            Android.Util.Log.Warn("BroteDeVivencias", $"Bloqueo falló: {ex.GetType().Name}");
            tcs.TrySetResult(Resultado.Cancelado);
        }
        return tcs.Task;
    }

    private sealed class Callback(TaskCompletionSource<Resultado> tcs) : BiometricPrompt.AuthenticationCallback
    {
        public override void OnAuthenticationSucceeded(BiometricPrompt.AuthenticationResult? result) =>
            tcs.TrySetResult(Resultado.Abierto);

        public override void OnAuthenticationError(BiometricErrorCode errorCode, ICharSequence? errString) =>
            tcs.TrySetResult(Resultado.Cancelado);

        // Un intento fallido no cierra el diálogo: el sistema deja reintentar.
        public override void OnAuthenticationFailed() { }
    }
}
