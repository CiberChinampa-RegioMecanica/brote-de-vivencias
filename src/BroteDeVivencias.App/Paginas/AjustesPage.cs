using BroteDeVivencias.Core;

namespace BroteDeVivencias.App.Paginas;

/// <summary>Ajustes: música, seguridad, privacidad y "acerca de".</summary>
public sealed class AjustesPage : ContentPage
{

    public AjustesPage()
    {
        Title = "Ajustes";
        BackgroundColor = Tema.Musgo;
        NavigationPage.SetHasNavigationBar(this, false);

        var musica = new Switch { IsToggled = Musica.Encendida, OnColor = Tema.Hoja, ThumbColor = Tema.Hueso, VerticalOptions = LayoutOptions.Center };
        musica.Toggled += (_, e) => Musica.Encendida = e.Value;
        SemanticProperties.SetDescription(musica, "Música del jardín");
        var filaMusica = Fila(Iconos.Musica, "Música del jardín", "Una melodía tranquila de bosque, en bucle. Se pausa cuando sales de la app.", musica);

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(22, 28, 22, 28),
                Spacing = 0,
                Children =
                {
                    Tema.Titulo("Ajustes", 34),
                    Raya(),
                    filaMusica,
                    Raya(),
                    Entrada(Iconos.Salvavidas, "Pedir ayuda", "911, tus jardineros y la Línea de la Vida. Siempre a la mano, sin candado.", () => this.UnaVez(() => new AyudaPage())),
                    Raya(),
                    Entrada(Iconos.Persona, "Perfil y jardineros", "Tus datos (opcionales) y tus personas de confianza.", () => this.Verificado("Tu perfil", () => new PerfilPage())),
                    Raya(),
                    Entrada(Iconos.Paleta, "Personalización", "Colores, degradados, escenas y horas de aviso.", () => this.UnaVez(() => new PersonalizacionPage())),
                    Raya(),
                    Entrada(Iconos.Candado, "Seguridad", "Tu candado y qué partes van bajo llave.", () => this.Verificado("Ajustes de seguridad", () => new SeguridadPage())),
                    Raya(),
                    Entrada(Iconos.Escudo, "Privacidad", "Qué pasa con tus datos. Nada sale de tu teléfono.", () => this.UnaVez(() => new PrivacidadPage())),
                    Raya(),
                    Entrada(Iconos.Libro, "Créditos y citas", "Los estudios e instituciones médicas en que se basan los tiempos y avisos.", () => this.UnaVez(() => new CreditosPage())),
                    Raya(),
                    Entrada(Iconos.Brote, "Acerca de", "Versión, licencia y créditos.", () => this.UnaVez(() => new AcercaDePage())),
                    Raya(),
                },
            },
        };
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Apariencia.Aplicar(this);
    }

    private static Grid Fila(string icono, string titulo, string detalle, View derecha)
    {
        var fila = new Grid
        {
            ColumnDefinitions = [new(GridLength.Auto), new(GridLength.Star), new(GridLength.Auto)],
            ColumnSpacing = 14,
            Padding = new Thickness(0, 14),
        };
        var i = Tema.Icono(icono, 22, Tema.Hoja);
        i.VerticalOptions = LayoutOptions.Start;
        fila.Add(i, 0);
        fila.Add(new VerticalStackLayout
        {
            Spacing = 2,
            Children = { Tema.Texto(titulo, 17, Tema.FuenteNegrita), Tema.Texto(detalle, 14, color: Tema.HuesoTenue) },
        }, 1);
        derecha.VerticalOptions = LayoutOptions.Center;
        fila.Add(derecha, 2);
        return fila;
    }

    private static BoxView Raya() => new() { HeightRequest = 1, Color = Tema.Linea };

    private static View Entrada(string icono, string titulo, string detalle, Func<Task> accion)
    {
        var parcela = Fila(icono, titulo, detalle, Tema.Icono(Iconos.Flecha, 18, Tema.HuesoTenue));
        SemanticProperties.SetDescription(parcela, $"{titulo}. {detalle}");
        var toque = new TapGestureRecognizer();
        toque.Tapped += async (_, _) => await accion();
        parcela.GestureRecognizers.Add(toque);
        return parcela;
    }


}

/// <summary>Política de privacidad: corta, honesta y verificable.</summary>
public sealed class PrivacidadPage : ContentPage
{
    public PrivacidadPage()
    {
        Title = "Privacidad";
        BackgroundColor = Tema.Musgo;
        var pila = new VerticalStackLayout { Padding = new Thickness(18, 20, 18, 28), Spacing = 12 };
        pila.Add(Tema.Titulo("Tu privacidad", 30));
        pila.Add(Tema.Texto("Brote de Vivencias está hecho para que lo que vives aquí sea solo tuyo.", 16));
        pila.Add(Tema.Texto(LineasDeAyuda.AvisoProfesional, 14, color: Tema.HuesoTenue));
        foreach (var (titulo, texto) in Puntos) pila.Add(Tema.Parcela(new VerticalStackLayout
        {
            Spacing = 4,
            Children = { Tema.Texto(titulo, 16, Tema.FuenteNegrita, Tema.Hoja), Tema.Texto(texto, 14) },
        }));
        Content = new ScrollView { Content = pila };
    }

    private static readonly (string, string)[] Puntos =
    [
        ("No recopilamos nada", "No hay cuentas, registros, analíticas, anuncios ni rastreadores. Nadie más que tú ve lo que registras."),
        ("Todo se queda en tu teléfono", "Tus árboles, logros y diario se guardan solo en este dispositivo, en una base de datos cifrada (SQLCipher) cuya llave vive en el almacenamiento seguro de Android."),
        ("Sin internet", "La versión de publicación no tiene permiso de internet: no puede enviar ni recibir nada. Los avisos se generan dentro del teléfono."),
        ("Sin empresas de por medio", "No usamos inicio de sesión de Google, Facebook ni de ninguna otra compañía, ni correo electrónico."),
        ("Sin copias en la nube", "Los respaldos automáticos y el paso de datos a otro teléfono están desactivados para esta app. Si la desinstalas, se borra todo."),
        ("Tu candado es tuyo", "Puedes usar el bloqueo del teléfono o un PIN o patrón propio. De tu PIN o patrón solo se guarda una huella cifrada (PBKDF2 con sal), nunca el original."),
    ];
}

public sealed class AcercaDePage : ContentPage
{
    public AcercaDePage()
    {
        Title = "Acerca de";
        BackgroundColor = Tema.Musgo;
        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(18, 20, 18, 28),
                Spacing = 12,
                Children =
                {
                    Tema.Titulo("Brote de Vivencias", 30),
                    Tema.Texto($"Versión {AppInfo.Current.VersionString}", 15, color: Tema.HuesoTenue),
                    Tema.Texto("Cada hábito que dejas es un árbol que crece. Un compañero tranquilo y privado para dejar malos hábitos, con tiempos basados en evidencia médica.", 16),
                    Tema.Parcela(new VerticalStackLayout
                    {
                        Spacing = 4,
                        Children =
                        {
                            Tema.Texto("Licencia", 16, Tema.FuenteNegrita, Tema.Hoja),
                            Tema.Texto("Licencia PolyForm Noncommercial: libre para uso personal, prohibido venderlo. No es una licencia de código abierto.", 14),
                        },
                    }),
                    Tema.Parcela(new VerticalStackLayout
                    {
                        Spacing = 4,
                        Children =
                        {
                            Tema.Texto("Música", 16, Tema.FuenteNegrita, Tema.Hoja),
                            Tema.Texto("\"Forest Ambience\" de TinyWorlds, en dominio público (CC0), vía OpenGameArt.", 14),
                        },
                    }),
                    Tema.Parcela(new VerticalStackLayout
                    {
                        Spacing = 4,
                        Children =
                        {
                            Tema.Texto("Escenas de fondo", 16, Tema.FuenteNegrita, Tema.Hoja),
                            Tema.Texto("Bosque, jardín, casa de campo y suburbio: composiciones hechas con piezas de Kenney (CC0), recoloreadas.", 14),
                        },
                    }),
                    Tema.Parcela(new VerticalStackLayout
                    {
                        Spacing = 4,
                        Children =
                        {
                            Tema.Texto("Avisos de terceros", 16, Tema.FuenteNegrita, Tema.Hoja),
                            Tema.Texto("SQLCipher, SQLite, .NET, fuentes Nunito y Lora, íconos Lucide y más. Parte del logo, los íconos y los textos se hicieron con ayuda de una IA (Claude).", 14),
                            AvisosBoton(),
                        },
                    }),
                    Tema.Parcela(new VerticalStackLayout
                    {
                        Spacing = 4,
                        Children =
                        {
                            Tema.Texto("No sustituye ayuda profesional", 16, Tema.FuenteNegrita, Tema.Miel),
                            Tema.Texto($"Si tu hábito pone en riesgo tu salud, busca apoyo médico. En México: Línea de la Vida {LineasDeAyuda.LineaDeLaVida} (gratis, 24 h). Urgencias: {LineasDeAyuda.Emergencias}.", 14),
                        },
                    }),
                },
            },
        };
    }

    private Button AvisosBoton()
    {
        var b = Tema.Boton("Ver licencias y avisos", Colors.Transparent, Tema.Hoja);
        b.Clicked += async (_, _) => await this.UnaVez(() => new AvisosPage());
        return b;
    }

}

/// <summary>Licencias de terceros, tal como las exigen sus autores (SQLCipher pide verlas dentro de la app).</summary>
public sealed class AvisosPage : ContentPage
{
    public AvisosPage()
    {
        Title = "Avisos de terceros";
        BackgroundColor = Tema.Musgo;
        var texto = Tema.Texto("Cargando…", 12);
        Content = new ScrollView { Content = new VerticalStackLayout { Padding = new Thickness(18, 16), Children = { texto } } };
        Cargar(texto);
    }

    private static async void Cargar(Label texto)
    {
        try
        {
            using var s = await FileSystem.OpenAppPackageFileAsync("AVISOS-DE-TERCEROS.txt");
            using var r = new StreamReader(s);
            texto.Text = await r.ReadToEndAsync();
        }
        catch (Exception) { texto.Text = "No se pudieron leer los avisos. Están en el repositorio, carpeta licencias."; }
    }
}

/// <summary>
/// Los estudios e instituciones en que se basa lo que dice la app. Solo fuentes oficiales o revistas con revisión
/// de pares (<see cref="CatalogoFuentes"/>). Es un panel general: no depende de los hábitos del usuario.
/// </summary>
public sealed class CreditosPage : ContentPage
{
    public CreditosPage()
    {
        Title = "Créditos y citas";
        BackgroundColor = Tema.Musgo;
        var pila = new VerticalStackLayout { Padding = new Thickness(18, 20, 18, 28), Spacing = 14 };
        pila.Add(Tema.Titulo("Créditos y citas", 30));
        pila.Add(Tema.Texto("Los tiempos, umbrales y avisos de esta app se basan en estas fuentes: instituciones de salud y artículos con revisión de pares. Ninguna es un blog, una noticia ni una página escrita por una IA.", 15));
        pila.Add(Tema.Texto("La app es un apoyo personal: no diagnostica, no trata y no sustituye a un profesional de la salud. Los enlaces se abren en tu navegador.", 15, color: Tema.HuesoTenue));

        foreach (var grupo in CatalogoFuentes.Todas.GroupBy(f => f.Tema))
        {
            var caja = new VerticalStackLayout { Spacing = 12 };
            caja.Add(Tema.Texto(grupo.Key, 18, Tema.FuenteTitulo, Tema.Hoja));
            foreach (var f in grupo) caja.Add(Fila(f));
            pila.Add(Tema.Parcela(caja));
        }
        Content = new ScrollView { Content = pila };
    }

    private View Fila(Fuente f)
    {
        var titulo = Tema.Texto(f.Titulo, 15, Tema.FuenteNegrita);
        var fila = new VerticalStackLayout
        {
            Spacing = 2,
            Children =
            {
                titulo,
                Tema.Texto(f.Institucion, 13, color: Tema.HuesoTenue),
                Tema.Texto(f.Respalda, 14),
                Tema.Texto(f.Enlace.Host + "  ↗", 13, Tema.FuenteNegrita, Tema.Hoja),
            },
            MinimumHeightRequest = 48,
        };
        SemanticProperties.SetDescription(fila, $"{f.Titulo}, {f.Institucion}. {f.Respalda} Abre el enlace en el navegador.");
        var toque = new TapGestureRecognizer();
        toque.Tapped += (_, _) => this.Correr(async () =>
        {
            try { await Launcher.Default.OpenAsync(f.Enlace); }
            catch (Exception) { await DisplayAlertAsync("No se pudo abrir", $"Copia este enlace en tu navegador:\n{f.Url}", "Entendido"); }
        });
        fila.GestureRecognizers.Add(toque);
        return fila;
    }
}
