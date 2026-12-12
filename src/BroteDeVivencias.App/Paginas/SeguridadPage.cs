using BroteDeVivencias.Core;

namespace BroteDeVivencias.App.Paginas;

/// <summary>
/// Panel de seguridad (se entra verificando al dueño). Cada seguro se enciende o apaga solo
/// después de verificar otra vez: clave de la app, bloqueo del teléfono, o ambos.
/// </summary>
public sealed class SeguridadPage : ContentPage, IPrivada, IConLlave
{
    private readonly VerticalStackLayout _pila = new() { Padding = new Thickness(18, 20), Spacing = 14 };
    private bool _ocupado;

    private bool _abrirRecuperacion;

    /// <param name="recuperar">Al abrirse, empieza de una vez el flujo "Recuperar desde una copia".</param>
    public SeguridadPage(bool recuperar = false)
    {
        _abrirRecuperacion = recuperar;
        Title = "Seguridad";
        BackgroundColor = Tema.Musgo;
        Content = new ScrollView { Content = _pila };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        this.Correr(async () =>
        {
            await Pintar();
            if (_abrirRecuperacion)
            {
                _abrirRecuperacion = false;
                await RecuperarCopia();
            }
        });
    }

    private async Task Pintar()
    {
        var tipo = await Seguridad.TipoAsync();
        bool propio = tipo != TipoCandado.Telefono;
        _pila.Clear();
        _pila.Add(Tema.Titulo("Seguridad", 30));

        _pila.Add(Tema.Texto("Tu candado", 19, Tema.FuenteTitulo, Tema.Hoja));
        _pila.Add(Tema.Parcela(new VerticalStackLayout
        {
            Spacing = 4,
            Children =
            {
                Tema.Texto(Seguridad.Nombre(tipo), 17, Tema.FuenteNegrita),
                Tema.Texto(propio
                    ? "Se guarda solo una huella cifrada (PBKDF2 con sal) en el almacenamiento seguro del teléfono."
                    : "Se abre con la misma huella, PIN o patrón de tu teléfono.", 14, color: Tema.HuesoTenue),
            },
        }));
        _pila.Add(Tema.Texto("Este candado protege tu jardín de quien tome tu teléfono desbloqueado o lo mire por encima del hombro. No protege contra quien tenga acceso total al teléfono (root): para eso, mantén el teléfono sin root y con el cifrado de Android encendido.", 14, color: Tema.HuesoTenue));
        var cambiar = Tema.Boton("Cambiar candado", Tema.MusgoClaro, Tema.Hueso);
        cambiar.Clicked += async (_, _) => await CambiarCandado();
        _pila.Add(cambiar);

        _pila.Add(Tema.Texto("Seguros", 19, Tema.FuenteTitulo, Tema.Hoja));
        _pila.Add(Tema.Texto("Toca un seguro para encenderlo o apagarlo. Cada cambio pide confirmar que eres tú.", 15, color: Tema.HuesoTenue));
        _pila.Add(Fila(Seguro.Logros, "Seguro de logros", "Pide verificación para abrir tu estante de trofeos."));
        _pila.Add(Fila(Seguro.Blog, "Seguro de blog botánico", "Pide verificación para abrir tu diario y tu registro de emociones."));
        _pila.Add(Fila(Seguro.General, "Seguro general", "Pide verificación cada vez que abres la app o vuelves a ella, y la oculta en capturas y en apps recientes."));
        _pila.Add(Fila(Seguro.DobleVerificacion, "Doble verificación",
            propio
                ? "Pide tu PIN o patrón de la app y además la huella, PIN o patrón del teléfono."
                : "Solo con un PIN o patrón propio.",
            habilitado: propio));

        _pila.Add(Tema.Texto("Copia de tu jardín", 19, Tema.FuenteTitulo, Tema.Hoja));
        _pila.Add(Tema.Texto("Guarda todo tu jardín en un archivo cifrado con una contraseña que tú eliges, para pasarlo a otro teléfono. Sin la contraseña nadie puede abrirlo.", 15, color: Tema.HuesoTenue));
        var guardar = Tema.Boton("Guardar una copia", Tema.MusgoClaro, Tema.Hueso);
        guardar.Clicked += async (_, _) => _ = await GuardarCopia();
        var recuperar = Tema.Boton("Recuperar desde una copia", Tema.MusgoClaro, Tema.Hueso);
        recuperar.Clicked += async (_, _) => await RecuperarCopia();
        _pila.Add(Tema.Texto(Servicios.TextoUltimaCopia(), 15, Tema.FuenteNegrita));
        _pila.Add(guardar);
        _pila.Add(recuperar);

        var apartadas = BasesApartadas.Listar(Servicios.RutaBase);
        if (apartadas.Count > 0)
        {
            long bytes = apartadas.Sum(f => new FileInfo(f).Length);
            _pila.Add(Tema.Texto("Datos apartados", 19, Tema.FuenteTitulo, Tema.Hoja));
            _pila.Add(Tema.Texto($"La app apartó {apartadas.Count} archivo(s) de datos anteriores ({bytes / 1024.0 / 1024.0:0.0} MB): una base que no se pudo abrir o la que tenías antes de recuperar una copia. Siguen cifrados. Si ya no los necesitas, bórralos para siempre.", 14));
            var borrar = Tema.Boton("Borrar datos apartados", Tema.MusgoClaro, Tema.Hueso);
            borrar.Clicked += (_, _) => this.Correr(BorrarApartadas);
            _pila.Add(borrar);
        }

        _pila.Add(Tema.Parcela(new VerticalStackLayout
        {
            Spacing = 6,
            Children =
            {
                Tema.Texto("Cómo cuidamos tus datos", 16, Tema.FuenteNegrita, Tema.Hoja),
                Tema.Texto("• Todo se guarda solo en este teléfono. La app no tiene permiso de internet.", 14),
                Tema.Texto("• No hay cuentas, correo ni inicio de sesión de ninguna empresa.", 14),
                Tema.Texto("• Los respaldos en la nube y el paso a otro teléfono están desactivados para esta app.", 14),
                Tema.Texto("• Si borras la app, se borra todo, salvo las copias cifradas que tú guardes.", 14),
                Tema.Texto("• Si pones el widget de jardinero, su nombre y número se guardan aparte sin cifrar para poder mostrarse. Al quitar el widget se borran.", 14),
            },
        }));
    }

    private View Fila(Seguro seguro, string titulo, string descripcion, bool habilitado = true)
    {
        // El switch solo muestra el estado: el cambio se hace al tocar la fila, después de verificar.
        var sw = new Switch { IsToggled = Seguridad.Activo(seguro), OnColor = Tema.Hoja, ThumbColor = Tema.Hueso, InputTransparent = true };
        var fila = new Grid
        {
            ColumnDefinitions = [new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)],
            ColumnSpacing = 12,
        };
        fila.Add(new VerticalStackLayout
        {
            Spacing = 4,
            Children = { Tema.Texto(titulo, 17, Tema.FuenteNegrita), Tema.Texto(descripcion, 14, color: Tema.HuesoTenue) },
        }, 0);
        sw.VerticalOptions = LayoutOptions.Center;
        fila.Add(sw, 1);

        var parcela = Tema.Parcela(fila);
        parcela.Opacity = habilitado ? 1 : 0.5;
        SemanticProperties.SetDescription(parcela, $"{titulo}: {(sw.IsToggled ? "encendido" : "apagado")}");
        if (habilitado)
        {
            var toque = new TapGestureRecognizer();
            toque.Tapped += async (_, _) => await Alternar(seguro, titulo, sw);
            parcela.GestureRecognizers.Add(toque);
        }
        return parcela;
    }

    private async Task Alternar(Seguro seguro, string titulo, Switch sw)
    {
        if (_ocupado) return;
        _ocupado = true;
        try
        {
            bool nuevo = !Seguridad.Activo(seguro);
            string accion = nuevo ? "Encender" : "Apagar";
            if (!await Seguridad.VerificarAsync(this, $"{accion} {titulo.ToLower(Tema.Cultura)}")) return;

            if (seguro == Seguro.DobleVerificacion && nuevo && await Bloqueo.PedirAsync("Doble verificación", "Comprueba el bloqueo del teléfono") != Bloqueo.Resultado.Abierto)
            {
                await DisplayAlertAsync("Falta el bloqueo del teléfono",
                    "Para la doble verificación, el teléfono necesita un PIN, patrón o huella y que lo confirmes.", "Entendido");
                return;
            }
            Seguridad.Cambiar(seguro, nuevo);
            // Al cerrarse la verificación la página ya se repintó con el estado viejo: se repinta de nuevo.
            await Pintar();
        }
        finally { _ocupado = false; }
    }

    private async Task<bool> GuardarCopia()
    {
        if (_ocupado) return false;
        _ocupado = true;
        string temporal = Path.Combine(FileSystem.CacheDirectory, "copia.jardin");
        try
        {
            if (!await Seguridad.VerificarAsync(this, "Guardar una copia del jardín")) return false;
            if (await ContrasenaCopiaPage.PedirAsync(Navigation, nueva: true) is not { } contrasena) return false;
            if (await Archivos.ElegirDondeGuardarAsync($"jardin-{DateTime.Now:yyyy-MM-dd}.jardin") is not { } destino) return false;
            await Task.Run(() => Servicios.ExportarCopia(temporal, contrasena));
            await Archivos.CopiarAAsync(temporal, destino);
            Servicios.MarcarCopiaGuardada();
            await Pintar();
            await DisplayAlertAsync("Copia guardada",
                "Para pasarla a otro teléfono, instala la app ahí y entra a Seguridad › Recuperar desde una copia. Necesitarás la contraseña.", "Entendido");
            return true;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("No se pudo guardar la copia", ex.Message, "Entendido");
            return false;
        }
        finally
        {
            File.Delete(temporal);
            _ocupado = false;
        }
    }

    private async Task BorrarApartadas()
    {
        var hay = BasesApartadas.Listar(Servicios.RutaBase);
        if (hay.Count == 0) { await Pintar(); return; }
        if (!await DisplayAlertAsync("¿Borrar los datos apartados?",
                "Se borrarán para siempre y no se pueden recuperar. Tu jardín actual no se toca.", "Borrar", "Cancelar")) return;
        var (n, _) = BasesApartadas.Borrar(Servicios.RutaBase);
        await DisplayAlertAsync("Listo", $"Se borraron {n} archivo(s).", "Entendido");
        await Pintar();
    }

    private async Task RecuperarCopia()
    {
        if (_ocupado) return;
        _ocupado = true;
        string temporal = Path.Combine(FileSystem.CacheDirectory, "abrir.jardin");
        try
        {
            if (!await Seguridad.VerificarAsync(this, "Recuperar desde una copia")) return;
            if (!await DisplayAlertAsync("¿Cambiar tu jardín por el de la copia?",
                    "Tu jardín de ahora dejará de verse: la app no tiene forma de volver a abrirlo. Conviene guardarlo antes.", "Elegir copia", "Cancelar"))
                return;
            if (await DisplayAlertAsync("¿Guardar primero una copia de tu jardín actual?",
                    "Así podrás volver a él si la copia que elijas no es la que buscabas.", "Guardar copia", "Seguir sin copia"))
            {
                _ocupado = false; // GuardarCopia toma su propio candado
                bool guardada = await GuardarCopia();
                _ocupado = true;
                if (!guardada) return; // sin copia de lo de ahora, no se cambia nada
            }
            if (await Archivos.ElegirArchivoAsync() is not { } origen) return;
            await Archivos.CopiarDeAsync(origen, temporal);
            while (true)
            {
                if (await ContrasenaCopiaPage.PedirAsync(Navigation, nueva: false) is not { } contrasena) return;
                try
                {
                    await Task.Run(() => Servicios.ImportarCopia(temporal, contrasena));
                    break;
                }
                catch (ContrasenaIncorrectaException ex)
                {
                    if (!await DisplayAlertAsync("No se pudo abrir", ex.Message, "Intentar otra vez", "Cancelar")) return;
                }
            }
            await DisplayAlertAsync("Jardín recuperado", "Tu jardín ya es el de la copia.", "Ver mi jardín");
            App.Reconstruir();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("No se pudo recuperar la copia", ex.Message, "Entendido");
        }
        finally
        {
            File.Delete(temporal);
            _ocupado = false;
        }
    }

    private async Task CambiarCandado()
    {
        if (_ocupado) return;
        _ocupado = true;
        try
        {
            if (!await Seguridad.VerificarAsync(this, "Confirma que eres tú")) return;
            await Navigation.PushModalAsync(new CrearClavePage(CrearClavePage.Motivo.Ajustes, async () =>
            {
                await Navigation.PopModalAsync();
                await Pintar();
            }));
        }
        finally { _ocupado = false; }
    }
}
