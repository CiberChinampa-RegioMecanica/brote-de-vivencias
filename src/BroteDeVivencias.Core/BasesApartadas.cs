namespace BroteDeVivencias.Core;

/// <summary>
/// Las bases que la app aparta sin borrar (<c>.ilegible-*</c> cuando se perdió la llave, <c>.antes-de-importar-*</c>
/// al recuperar una copia). Siguen cifradas, pero son datos de salud que el usuario debe poder olvidar.
/// </summary>
public static class BasesApartadas
{
    /// <summary>Archivos apartados junto a <paramref name="rutaBase"/> (con sus -wal, -shm y -journal). Nunca la base viva.</summary>
    public static IReadOnlyList<string> Listar(string rutaBase)
    {
        string? dir = Path.GetDirectoryName(rutaBase);
        if (dir is null || !Directory.Exists(dir)) return [];
        string nombre = Path.GetFileName(rutaBase) + ".";
        return [.. Directory.EnumerateFiles(dir).Where(f =>
        {
            string archivo = Path.GetFileName(f);
            if (!archivo.StartsWith(nombre, StringComparison.Ordinal)) return false;
            string resto = archivo[nombre.Length..];
            return resto.StartsWith("ilegible-", StringComparison.Ordinal) || resto.StartsWith("antes-de-importar-", StringComparison.Ordinal);
        })];
    }

    /// <summary>Sobrescribe con ceros y borra cada archivo apartado. Devuelve cuántos y cuántos bytes.</summary>
    public static (int Archivos, long Bytes) Borrar(string rutaBase)
    {
        int n = 0;
        long bytes = 0;
        foreach (var f in Listar(rutaBase))
        {
            long largo = new FileInfo(f).Length;
            // shortcut: la sobrescritura no garantiza nada en memoria flash (nivelación de desgaste); el cifrado es la protección real.
            using (var s = new FileStream(f, FileMode.Open, FileAccess.Write))
            {
                var ceros = new byte[81920];
                for (long hecho = 0; hecho < largo; hecho += ceros.Length) s.Write(ceros, 0, (int)Math.Min(ceros.Length, largo - hecho));
                s.Flush(true);
            }
            File.Delete(f);
            n++;
            bytes += largo;
        }
        return (n, bytes);
    }
}
