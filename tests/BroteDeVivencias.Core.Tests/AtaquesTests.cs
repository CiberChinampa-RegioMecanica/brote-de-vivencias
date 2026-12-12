using BroteDeVivencias.Core;
using SQLite;

namespace BroteDeVivencias.Core.Tests;

/// <summary>
/// Entradas hostiles: texto con inyección SQL en todo lo que escribe el usuario y archivos de otro tipo
/// (imagen, zip, pdf, texto, bases sin cifrar con triggers) presentados como si fueran una copia.
/// </summary>
public sealed class AtaquesTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("brote-ataques-").FullName;
    private string Base => Path.Combine(_dir, "jardin.db3");
    private const string Contrasena = "girasol de mayo 7";
    private const string Llave = "00112233445566778899aabbccddeeff00112233445566778899aabbccddeeff";

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private static readonly string[] Inyecciones =
    [
        "'; DROP TABLE Habitos; --",
        "\" OR 1=1 --",
        "x'); DELETE FROM Estadisticas; --",
        "Robert'); DROP TABLE Diario;--",
        "%' OR '1'='1",
        "\\'; ATTACH DATABASE '/tmp/robado.db' AS x; --",
        "\0'; PRAGMA key='otra'; --",
    ];

    [Fact]
    public void TextoConInyeccionSql_SeGuardaComoTexto_YNoToca_LaBase()
    {
        using var store = new SqliteGardenStore(Base, llave: Llave);
        var dia = new DateOnly(2026, 11, 20);
        store.GuardarEstadisticas(new Dictionary<string, int> { ["racha:Alcohol"] = 7 });
        foreach (var (texto, i) in Inyecciones.Select((x, i) => (x, i)))
        {
            store.GuardarEntrada(new EntradaDiario(dia.AddDays(i), Animo: 3, Nota: texto));
            store.GuardarJardinero(new Jardinero(Guid.NewGuid(), texto.Length > Perfil.LargoMaximoTexto ? texto[..Perfil.LargoMaximoTexto] : texto, "5512345678"));
            store.GuardarPerfil(new Perfil(Nombre: texto, Correo: null));
        }

        // Lo escrito vuelve idéntico y nada se borró ni se creó.
        var notas = store.Diario().ToDictionary(e => e.Dia, e => e.Nota);
        for (int i = 0; i < Inyecciones.Length; i++) Assert.Equal(Inyecciones[i], notas[dia.AddDays(i)]);
        Assert.Equal(Inyecciones.Length, store.Jardineros().Count);
        Assert.Equal(Inyecciones[^1], store.Perfil().Nombre);
        Assert.Equal(7, store.Estadisticas()["racha:Alcohol"]);
        Assert.Equal(SqliteGardenStore.VersionActual, store.VersionEsquema);
    }

    [Fact]
    public void ClaveDeLaBase_ConComillasOSql_SeRechazaAntesDeInterpolar()
    {
        foreach (var mala in new[] { "", "abc\"; DROP TABLE Habitos; --", "x' OR '1", "con espacio", "a;b", "ñandú" })
            Assert.Throws<ArgumentException>(() => SqliteGardenStore.ClaveDirecta(mala));
        Assert.Equal($"x'{Llave}'", SqliteGardenStore.ClaveDirecta(Llave));
        Assert.Equal("AbC+/9==", SqliteGardenStore.ClaveDirecta("AbC+/9=="));
    }

    [Fact]
    public void EliminarEstadisticasDe_ConComodinesYComillas_NoBorraDeMas()
    {
        using var store = new SqliteGardenStore(Base, llave: Llave);
        store.GuardarEstadisticas(new Dictionary<string, int> { ["racha:Alcohol"] = 1, ["muertesA:%"] = 2, ["x_y"] = 3 });
        store.EliminarEstadisticasDe(Guid.NewGuid());
        Assert.Equal(3, store.Estadisticas().Count);
    }

    // ---- archivos disfrazados presentados como una copia ----

    private static readonly byte[] CabeceraPng = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] CabeceraJpeg = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46];
    private static readonly byte[] CabeceraZip = [0x50, 0x4B, 0x03, 0x04];
    private static readonly byte[] CabeceraPdf = "%PDF-1.7\n"u8.ToArray();
    private static readonly byte[] CabeceraSqlite = "SQLite format 3\0"u8.ToArray();

    private static byte[] Con(byte[] cabecera, int relleno, byte valor = 0x41)
    {
        var b = new byte[cabecera.Length + relleno];
        cabecera.CopyTo(b, 0);
        Array.Fill(b, valor, cabecera.Length, relleno);
        return b;
    }

    public static IEnumerable<object[]> Disfraces() =>
    [
        ["vacio", Array.Empty<byte>()],
        ["un-byte", new byte[] { 0x00 }],
        ["png-con-basura", Con(CabeceraPng, 4096)],
        ["jpeg-con-basura", Con(CabeceraJpeg, 4096, 0xFF)],
        ["zip-con-basura", Con(CabeceraZip, 4096)],
        ["pdf-con-basura", Con(CabeceraPdf, 4096)],
        ["texto-con-sql", "'; DROP TABLE Habitos; ATTACH DATABASE '/tmp/x' AS y; --"u8.ToArray()],
        ["texto-con-un-hash", "5f4dcc3b5aa765d61d8327deb882cf99 e10adc3949ba59abbe56e057f20f883e"u8.ToArray()],
        ["cabecera-sqlite-truncada", CabeceraSqlite],
        ["cabecera-sqlite-y-basura", Con(CabeceraSqlite, 8192, 0x7F)],
        ["ceros-del-tamano-de-una-pagina", new byte[4096]],
        ["aleatorio", Aleatorio(20_000)],
    ];

    private static byte[] Aleatorio(int n) { var b = new byte[n]; new Random(1234).NextBytes(b); return b; }

    [Theory]
    [MemberData(nameof(Disfraces))]
    public void ArchivoDeOtroTipo_NoEsUnaCopia_YNoDejaRastro(string nombre, byte[] contenido)
    {
        using (var store = new SqliteGardenStore(Base, llave: Llave)) store.GuardarEstadisticas(new Dictionary<string, int> { ["racha:Alcohol"] = 9 });
        string archivo = Path.Combine(_dir, nombre + ".png"); // la extensión no importa: se mira el contenido
        File.WriteAllBytes(archivo, contenido);

        var ex = Record.Exception(() => Respaldo.Preparar(archivo, Contrasena, Base, Llave));

        Assert.True(ex is ContrasenaIncorrectaException or InvalidDataException, $"{nombre}: {ex?.GetType().Name ?? "no falló"}");
        Assert.DoesNotContain("SQL", ex!.Message, StringComparison.OrdinalIgnoreCase);
        Assert.False(File.Exists(Base + ".importada"), "no debe quedar una copia preparada");
        using var tras = new SqliteGardenStore(Base, llave: Llave);
        Assert.Equal(9, tras.Estadisticas()["racha:Alcohol"]); // la base propia sigue intacta
    }

    [Fact]
    public void BaseSinCifrar_ConTriggerQueEscribeFuera_NoEntra_Ni_SeEjecuta()
    {
        string marca = Path.Combine(_dir, "ejecutado.txt");
        string archivo = Path.Combine(_dir, "armada.jardin");
        using (var c = new SQLiteConnection(archivo))
        {
            c.Execute("CREATE TABLE Habitos(Id TEXT)");
            c.Execute("CREATE TRIGGER t AFTER INSERT ON Habitos BEGIN SELECT 1; END");
            c.Execute("PRAGMA user_version = 5");
        }

        var ex = Record.Exception(() => Respaldo.Preparar(archivo, Contrasena, Base, Llave));

        Assert.True(ex is ContrasenaIncorrectaException or InvalidDataException);
        Assert.False(File.Exists(marca));
        Assert.False(File.Exists(Base + ".importada"));
    }

    [Fact]
    public void UnaCopiaDeVerdad_ConLaContrasenaCorrecta_SigueEntrando()
    {
        string archivo = Path.Combine(_dir, "buena.jardin");
        using (var store = new SqliteGardenStore(Base, llave: Llave))
        {
            store.GuardarEstadisticas(new Dictionary<string, int> { ["racha:Alcohol"] = 4 });
            Respaldo.Exportar(store, archivo, Contrasena);
        }
        string otra = Path.Combine(_dir, "otro", "jardin.db3");
        Directory.CreateDirectory(Path.GetDirectoryName(otra)!);
        string preparada = Respaldo.Preparar(archivo, Contrasena, otra, Llave);
        Assert.True(File.Exists(preparada));
        Assert.Throws<ContrasenaIncorrectaException>(() => Respaldo.Preparar(archivo, "otra contraseña larga 1", otra, Llave));
    }
}
