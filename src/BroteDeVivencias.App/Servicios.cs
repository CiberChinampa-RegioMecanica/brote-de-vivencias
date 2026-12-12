using BroteDeVivencias.Core;

namespace BroteDeVivencias.App;

public static class Servicios
{
    private const string NombreBaseDeDatos = "jardin.db3";

    // Guarda _jardin/_store: la UI, el receptor de avisos y el widget lo piden desde hilos distintos,
    // y ImportarCopia no debe dejar que reabran la base vieja a medio cambiar.
    private static readonly object _cerrojo = new();
    private static GardenService? _jardin;
    private static SqliteGardenStore? _store;

    public static GardenService Jardin
    {
        get
        {
            lock (_cerrojo)
            {
                if (_jardin is not null) return _jardin;
                var (archivo, reloj) = Configuracion();
                _store = SqliteGardenStore.AbrirOApartar(Path.Combine(FileSystem.AppDataDirectory, archivo), LlaveDeDatos(), out var apartada);
                if (apartada is not null) Preferences.Default.Set(ClaveApartada, true);
                return _jardin = new GardenService(_store, new GrowthStageCalculator(reloj));
            }
        }
    }

    /// <summary>Ruta de la base viva; las apartadas (<see cref="BasesApartadas"/>) quedan a su lado.</summary>
    public static string RutaBase => Path.Combine(FileSystem.AppDataDirectory, Configuracion().Archivo);

    public static bool HayJardin => File.Exists(Path.Combine(FileSystem.AppDataDirectory, Configuracion().Archivo));

    private const string ClaveApartada = "datos.apartada";

    /// <summary>
    /// True una sola vez si la base no se pudo descifrar y se empezó de cero (la vieja quedó apartada
    /// en el teléfono, sin borrar). La página del jardín lo avisa.
    /// </summary>
    public static bool TomarAvisoDeDatosApartados()
    {
        if (!Preferences.Default.Get(ClaveApartada, false)) return false;
        Preferences.Default.Remove(ClaveApartada);
        return true;
    }

    private const string ClaveUltimaCopia = "copia.ultima";
    private const string ClaveUltimoRecordatorio = "copia.recordada";

    private static DateOnly? Fecha(string clave) =>
        DateOnly.TryParseExact(Preferences.Default.Get(clave, ""), "yyyy-MM-dd", out var f) ? f : null;

    private static void GuardarFecha(string clave, DateOnly f) => Preferences.Default.Set(clave, f.ToString("yyyy-MM-dd"));

    private static DateOnly HoyLocal => DateOnly.FromDateTime(DateTime.Now);

    /// <summary>Anota que hoy se guardó una copia (se llama solo cuando el archivo ya quedó en su destino).</summary>
    public static void MarcarCopiaGuardada() => GuardarFecha(ClaveUltimaCopia, HoyLocal);

    public static string TextoUltimaCopia() => Respaldo.TextoUltimaCopia(Fecha(ClaveUltimaCopia), HoyLocal);

    /// <summary>True una vez al mes si hace falta recordar la copia. La primera vez solo empieza a contar.</summary>
    public static bool TocaRecordarCopia()
    {
        var hoy = HoyLocal;
        if (Fecha(ClaveUltimaCopia) is null && Fecha(ClaveUltimoRecordatorio) is null)
        {
            GuardarFecha(ClaveUltimoRecordatorio, hoy);
            return false;
        }
        if (!Respaldo.TocaRecordarCopia(Fecha(ClaveUltimaCopia), Fecha(ClaveUltimoRecordatorio), hoy)) return false;
        GuardarFecha(ClaveUltimoRecordatorio, hoy);
        return true;
    }

    /// <summary>Guarda una copia de todo el jardín en <paramref name="destino"/>, cifrada con la contraseña.</summary>
    public static void ExportarCopia(string destino, string contrasena)
    {
        SqliteGardenStore store;
        lock (_cerrojo)
        {
            _ = Jardin; // abre la base si aún no
            store = _store!;
        }
        Respaldo.Exportar(store, destino, contrasena);
    }

    /// <summary>
    /// Cambia el jardín por el de la copia. La base actual se aparta sin borrar (devuelve adónde).
    /// Lanza <see cref="ContrasenaIncorrectaException"/> sin tocar nada si la contraseña no abre.
    /// </summary>
    public static string? ImportarCopia(string archivo, string contrasena)
    {
        string ruta = Path.Combine(FileSystem.AppDataDirectory, Configuracion().Archivo);
        string preparada = Respaldo.Preparar(archivo, contrasena, ruta, LlaveDeDatos());
        lock (_cerrojo)
        {
            _store?.Dispose();
            _store = null;
            _jardin = null;
            var anterior = Respaldo.Instalar(preparada, ruta);
#if ANDROID
            JardineroWidget.Sincronizar(Jardin.Jardineros().FirstOrDefault());
#endif
            return anterior;
        }
    }

    private const string ClaveLlave = "datos.llave";

    /// <summary>
    /// Llave de cifrado de la base: 32 bytes al azar creados la primera vez y guardados en SecureStorage
    /// (protegido por el Keystore de Android). Nunca sale del teléfono ni depende del PIN.
    /// </summary>
    private const string ClaveHorario = "avisos.horario";

    /// <summary>Horas de los avisos del día (Personalización).</summary>
    public static HorarioDeAvisos Horario
    {
        get => HorarioDeAvisos.Leer(Preferences.Default.Get(ClaveHorario, ""));
        set => Preferences.Default.Set(ClaveHorario, value.Serializar());
    }

    public static string LlaveDeDatos()
    {
        // SecureStorage es asíncrono; Task.Run evita bloquear el hilo de la UI esperándolo.
        return Task.Run(async () =>
        {
            var llave = await SecureStorage.Default.GetAsync(ClaveLlave);
            if (llave is not null) return llave;
            llave = SqliteGardenStore.NuevaLlave();
            await SecureStorage.Default.SetAsync(ClaveLlave, llave);
            return llave;
        }).GetAwaiter().GetResult();
    }

    private static (string Archivo, TimeProvider Reloj) Configuracion() => (NombreBaseDeDatos, TimeProvider.System);
}
