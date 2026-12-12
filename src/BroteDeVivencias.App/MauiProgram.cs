namespace BroteDeVivencias.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("Nunito-Regular.ttf", Tema.Fuente);
                fonts.AddFont("Nunito-Bold.ttf", Tema.FuenteNegrita);
                fonts.AddFont("JardinSerif-SemiBold.ttf", Tema.FuenteTitulo);
                fonts.AddFont("Lucide.ttf", Tema.FuenteIconos);
            });

#if ANDROID
        // Diario, perfil y claves: que el teclado no aprenda lo que se escribe aquí (Gboard y otros
        // guardan palabras para sugerirlas después, fuera de la base cifrada).
        const Android.Views.InputMethods.ImeAction sinAprenderBandera = (Android.Views.InputMethods.ImeAction)Android.Views.InputMethods.ImeFlags.NoPersonalizedLearning;
        // MAUI reescribe ImeOptions al cambiar ReturnType, así que la bandera también se repone al recibir el foco
        // (justo antes de que el teclado lea las opciones del campo).
        static void SinAprender(Android.Widget.EditText campo)
        {
            campo.ImeOptions |= sinAprenderBandera;
            campo.FocusChange -= AlEnfocar;
            campo.FocusChange += AlEnfocar;
        }
        static void AlEnfocar(object? campo, Android.Views.View.FocusChangeEventArgs e)
        {
            if (e.HasFocus && campo is Android.Widget.EditText t) t.ImeOptions |= sinAprenderBandera;
        }
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("SinAprender", (h, _) => SinAprender(h.PlatformView));
        Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping("SinAprender", (h, _) => SinAprender(h.PlatformView));
        // Sin gestores de contraseñas ni autocompletado de Android: ningún campo de la app es un inicio de sesión.
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("SinAutocompletar", (h, _) => h.PlatformView.ImportantForAutofill = Android.Views.ImportantForAutofill.NoExcludeDescendants);
        Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping("SinAutocompletar", (h, _) => h.PlatformView.ImportantForAutofill = Android.Views.ImportantForAutofill.NoExcludeDescendants);
#endif

        return builder.Build();
    }
}
