using SQLite;

namespace BroteDeVivencias.Core;

/// <summary>El archivo no abre con esa contraseña (o no es una copia del jardín).</summary>
public sealed class ContrasenaIncorrectaException() : Exception("La contraseña no abre esta copia, o el archivo no es una copia del jardín.");

/// <summary>
/// Copia del jardín en un archivo cifrado con una contraseña que elige el usuario, para pasarlo a
/// otro teléfono. Es una base SQLCipher completa: lo que se exporta es exactamente lo guardado.
/// La contraseña nunca se guarda: sin ella, el archivo no se puede abrir.
/// </summary>
public static class Respaldo
{
    /// <summary>El archivo puede salir del teléfono y atacarse sin límite de intentos: pide largo.</summary>
    public const int MinimoContrasena = 12;

    /// <summary>Una copia del jardín pesa pocos MB; un archivo mayor es otra cosa (y al preparar se duplica en disco).</summary>
    public const long MaximoBytes = 20L * 1024 * 1024;

    public static string? ProblemaContrasena(string contrasena) =>
        string.IsNullOrWhiteSpace(contrasena) || contrasena.Trim().Length < MinimoContrasena
            ? $"Usa al menos {MinimoContrasena} caracteres (una frase corta es fácil de recordar y difícil de adivinar)."
            : ClaveLocal.EsTrivial(contrasena.Trim()) || ClaveLocal.EsComun(contrasena.Trim())
                ? "Esa contraseña es muy fácil de adivinar (repetida, una secuencia o una palabra muy común con números). Prueba con una frase de varias palabras."
                : null;

    public static void Exportar(SqliteGardenStore store, string destino, string contrasena)
    {
        if (ProblemaContrasena(contrasena) is { } problema) throw new ArgumentException(problema, nameof(contrasena));
        string temporal = destino + ".escribiendo";
        File.Delete(temporal);
        try
        {
            store.ExportarA(temporal, contrasena);
            File.Move(temporal, destino, overwrite: true);
        }
        finally { File.Delete(temporal); }
    }

    /// <summary>
    /// Abre la copia con la contraseña y la deja lista, cifrada con la llave de este teléfono, junto a
    /// <paramref name="rutaBase"/>. No toca la base actual. Devuelve la ruta preparada.
    /// </summary>
    public static string Preparar(string archivo, string contrasena, string rutaBase, string llave)
    {
        if (!File.Exists(archivo)) throw new FileNotFoundException("No se encontró el archivo de la copia.", archivo);
        string preparada = rutaBase + ".importada";
        File.Delete(preparada);
        try
        {
            // Create: ATTACH hereda las banderas y debe poder crear la copia preparada; la existencia del archivo ya se comprobó arriba.
            using var copia = new SQLiteConnection(new SQLiteConnectionString(archivo, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create, true, key: contrasena));
            // El archivo viene de fuera: se trata como no confiable (recomendaciones de SQLite para bases ajenas).
            copia.Execute("PRAGMA trusted_schema = OFF");
            copia.Execute("PRAGMA cell_size_check = ON");
            int version;
            try { version = copia.ExecuteScalar<int>("PRAGMA user_version"); copia.ExecuteScalar<int>("SELECT count(*) FROM sqlite_master"); }
            catch (SQLiteException e) when (e.Result is SQLite3.Result.NonDBFile or SQLite3.Result.Corrupt) { throw new ContrasenaIncorrectaException(); }
            // Un archivo de otro tipo (imagen, zip, texto) con otro fallo de SQLite: tampoco es una copia, y sin mensajes técnicos.
            catch (SQLiteException) { throw new InvalidDataException("Ese archivo no es una copia de Brote de Vivencias."); }
            if (version < 1) throw new ContrasenaIncorrectaException();
            // Solo las tablas de la app: una copia armada a mano con tablas de relleno no entra (y se duplicaría en disco).
            if (copia.QueryScalars<string>("SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite\\_%' ESCAPE '\\'")
                    .Any(t => !SqliteGardenStore.TablasConocidas.Contains(t)))
                throw new InvalidDataException("Esta copia está dañada o no la hizo la app: no se puede recuperar.");
            // La app nunca crea triggers ni vistas: si los trae, la copia se armó a mano y no entra.
            if (copia.ExecuteScalar<int>("SELECT count(*) FROM sqlite_master WHERE type IN ('trigger', 'view')") > 0
                || copia.ExecuteScalar<string>("PRAGMA quick_check") != "ok")
                throw new InvalidDataException("Esta copia está dañada o no la hizo la app: no se puede recuperar.");
            if (version > SqliteGardenStore.VersionActual)
                throw new InvalidOperationException("Esta copia viene de una versión más nueva de la app. Actualiza la app primero.");

            copia.Execute("ATTACH DATABASE ? AS nueva KEY ?", preparada, SqliteGardenStore.ClaveDirecta(llave));
            copia.ExecuteScalar<string>("SELECT sqlcipher_export('nueva')");
            copia.Execute($"PRAGMA nueva.user_version = {version}");
            copia.Execute("DETACH DATABASE nueva");
        }
        catch
        {
            File.Delete(preparada);
            throw;
        }
        // Comprueba que abre, la lleva al esquema actual y que sus filas son válidas, antes de cambiar nada.
        try
        {
            using var store = new SqliteGardenStore(preparada, llave: llave);
            Validar(store);
        }
        catch
        {
            File.Delete(preparada);
            throw;
        }
        return preparada;
    }

    private static bool FechaVerosimil(DateOnly f) => f.Year is >= 2000 and <= 2200;

    /// <summary>La copia viene de fuera: sus filas se revisan con las mismas reglas con que la app las escribiría.</summary>
    private static void Validar(SqliteGardenStore store)
    {
        const string Dañada = "Esta copia está dañada o no la hizo la app: no se puede recuperar.";
        try
        {
            foreach (var r in store.Cargar())
            {
                CheatDaySchedule.Validar(r.Habito);
                if (!FechaVerosimil(r.Habito.FechaDeInicioRachaActual) || (r.Estado.UltimoDiaEvaluado != default && !FechaVerosimil(r.Estado.UltimoDiaEvaluado))) // default = árbol aún sin evaluar
                    throw new InvalidDataException(Dañada);
            }
            var jardineros = store.Jardineros();
            if (jardineros.Count > Jardinero.Maximo
                || jardineros.Any(j => string.IsNullOrWhiteSpace(j.Nombre) || j.Nombre.Length > Perfil.LargoMaximoTexto
                    || !Jardinero.TelefonoGuardadoValido(j.Telefono)))
                throw new InvalidDataException(Dañada);
            if (store.Perfil().Problema() is not null || store.Diario().Any(e => e.Problema() is not null))
                throw new InvalidDataException(Dañada);
        }
        catch (Exception e) when (e is FormatException or ArgumentException or OverflowException)
        {
            throw new InvalidDataException(Dañada, e);
        }
    }

    /// <summary>
    /// Pone la copia preparada en lugar de la base (que debe estar cerrada). La base anterior se
    /// aparta, nunca se borra; devuelve adónde (null si no había).
    /// </summary>
    public static string? Instalar(string preparada, string rutaBase)
    {
        string? anterior = null;
        if (File.Exists(rutaBase))
        {
            anterior = $"{rutaBase}.antes-de-importar-{DateTime.UtcNow:yyyyMMddHHmmss}";
            SqliteGardenStore.MoverBase(rutaBase, anterior);
        }
        try { File.Move(preparada, rutaBase); }
        catch
        {
            // Sin copia puesta, la app abriría una base vacía: se devuelve la que estaba.
            if (anterior is not null) SqliteGardenStore.MoverBase(anterior, rutaBase);
            throw;
        }
        return anterior;
    }

    public const int DiasEntreRecordatorios = 30;

    /// <summary>Texto para Seguridad: cuánto hace de la última copia guardada.</summary>
    public static string TextoUltimaCopia(DateOnly? ultima, DateOnly hoy) =>
        ultima is not { } u ? "Aún no has guardado ninguna copia."
        : hoy.DayNumber - u.DayNumber is <= 0 ? "Última copia: hoy"
        : hoy.DayNumber - u.DayNumber == 1 ? "Última copia: hace 1 día"
        : $"Última copia: hace {hoy.DayNumber - u.DayNumber} días";

    /// <summary>
    /// ¿Toca el recordatorio mensual? Cuenta desde lo más reciente entre la última copia y el último recordatorio.
    /// Sin ninguno de los dos no se avisa (quien llama empieza a contar desde hoy).
    /// </summary>
    public static bool TocaRecordarCopia(DateOnly? ultimaCopia, DateOnly? ultimoRecordatorio, DateOnly hoy)
    {
        var desde = (ultimaCopia, ultimoRecordatorio) switch
        {
            (null, null) => (DateOnly?)null,
            ({ } c, null) => c,
            (null, { } r) => r,
            ({ } c, { } r) => c > r ? c : r,
        };
        return desde is { } d && hoy.DayNumber - d.DayNumber >= DiasEntreRecordatorios;
    }
}
