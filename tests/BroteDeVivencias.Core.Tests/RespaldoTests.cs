using BroteDeVivencias.Core;

namespace BroteDeVivencias.Core.Tests;

public sealed class RespaldoTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("jardin-respaldo-").FullName;
    private string Base => Path.Combine(_dir, "jardin.db3");
    private string Archivo => Path.Combine(_dir, "mi-jardin.jardin");
    private const string Contrasena = "girasol de mayo 7";

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private static HabitRecord Registro() => new()
    {
        Habito = new Habit { Categoria = MalHabito.Azucares, EspecieDeArbol = "Naranjo", Tipo = HabitType.Moderable, FechaDeInicioRachaActual = new DateOnly(2026, 1, 1), DiasDeCrecimiento = 42 },
        Estado = new StrikeState(),
    };

    private string ExportarJardin(string llave)
    {
        using var store = new SqliteGardenStore(Base, llave: llave);
        store.Guardar(Registro());
        store.GuardarJardinero(new Jardinero(Guid.NewGuid(), "Ana", "5512345678"));
        store.GuardarEntrada(new EntradaDiario(new DateOnly(2026, 11, 20), Animo: 4));
        Respaldo.Exportar(store, Archivo, Contrasena);
        return llave;
    }

    private static readonly DateOnly Hoy = new(2026, 11, 30);

    [Theory]
    [InlineData(null, "Aún no has guardado ninguna copia.")]
    [InlineData(0, "Última copia: hoy")]
    [InlineData(1, "Última copia: hace 1 día")]
    [InlineData(12, "Última copia: hace 12 días")]
    public void TextoUltimaCopia_DiceCuantoHace(int? dias, string esperado) =>
        Assert.Equal(esperado, Respaldo.TextoUltimaCopia(dias is { } d ? Hoy.AddDays(-d) : null, Hoy));

    [Theory]
    [InlineData(null, null, false)]  // instalación nueva: se empieza a contar, no se avisa
    [InlineData(5, null, false)]
    [InlineData(30, null, true)]
    [InlineData(40, 10, false)]      // ya se recordó hace poco
    [InlineData(70, 30, true)]
    [InlineData(null, 30, true)]     // nunca hizo copia, pero ya pasó un mes desde que se empezó a contar
    [InlineData(null, 3, false)]
    public void TocaRecordarCopia_UnaVezAlMes(int? diasCopia, int? diasRecordada, bool esperado) =>
        Assert.Equal(esperado, Respaldo.TocaRecordarCopia(
            diasCopia is { } c ? Hoy.AddDays(-c) : null, diasRecordada is { } r ? Hoy.AddDays(-r) : null, Hoy));

    [Fact]
    public void Exportar_EImportarEnOtroTelefono_ConservaTodo()
    {
        ExportarJardin(SqliteGardenStore.NuevaLlave());
        File.Delete(Base); // otro teléfono: no hay base ni la misma llave
        var llaveNueva = SqliteGardenStore.NuevaLlave();

        string preparada = Respaldo.Preparar(Archivo, Contrasena, Base, llaveNueva);
        string? anterior = Respaldo.Instalar(preparada, Base);

        Assert.Null(anterior);
        using var store = new SqliteGardenStore(Base, llave: llaveNueva);
        Assert.Equal("Naranjo", Assert.Single(store.Cargar()).Habito.EspecieDeArbol);
        Assert.Equal("Ana", Assert.Single(store.Jardineros()).Nombre);
        Assert.Equal(4, Assert.Single(store.Diario()).Animo);
        Assert.Equal(SqliteGardenStore.VersionActual, store.VersionEsquema);
    }

    [Fact]
    public void ElArchivo_EstaCifrado()
    {
        ExportarJardin(SqliteGardenStore.NuevaLlave());
        Assert.False(SqliteGardenStore.EstaEnClaro(Archivo));
        Assert.DoesNotContain("Naranjo", System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(Archivo)));
    }

    [Fact]
    public void ContrasenaIncorrecta_NoTocaNada()
    {
        var llave = ExportarJardin(SqliteGardenStore.NuevaLlave());
        var antes = File.ReadAllBytes(Base);

        Assert.Throws<ContrasenaIncorrectaException>(() => Respaldo.Preparar(Archivo, "otra contraseña", Base, llave));

        Assert.Equal(antes, File.ReadAllBytes(Base));
        Assert.Equal(["jardin.db3", "mi-jardin.jardin"], Directory.GetFiles(_dir).Select(Path.GetFileName).Order());
    }

    [Fact]
    public void ArchivoQueNoEsRespaldo_Lanza()
    {
        File.WriteAllBytes(Archivo, System.Security.Cryptography.RandomNumberGenerator.GetBytes(8192));
        Assert.Throws<ContrasenaIncorrectaException>(() => Respaldo.Preparar(Archivo, Contrasena, Base, SqliteGardenStore.NuevaLlave()));
    }

    [Fact]
    public void Instalar_ApartaLaBaseActual_SinBorrarla()
    {
        var llave = ExportarJardin(SqliteGardenStore.NuevaLlave());
        var actual = File.ReadAllBytes(Base);

        string? anterior = Respaldo.Instalar(Respaldo.Preparar(Archivo, Contrasena, Base, llave), Base);

        Assert.NotNull(anterior);
        Assert.Equal(actual, File.ReadAllBytes(anterior));
        using var store = new SqliteGardenStore(Base, llave: llave);
        Assert.Single(store.Cargar());
    }

    [Theory]
    [InlineData("")]
    [InlineData("corta")]
    [InlineData("         ")]
    [InlineData("aaaaaaaaaaaa")]   // un solo carácter repetido
    [InlineData("1234567890")]     // secuencia
    [InlineData("0987654321")]
    public void ContrasenaDebil_NoExporta(string debil)
    {
        using var store = new SqliteGardenStore(Base, llave: SqliteGardenStore.NuevaLlave());
        Assert.Throws<ArgumentException>(() => Respaldo.Exportar(store, Archivo, debil));
        Assert.False(File.Exists(Archivo));
    }

    [Fact]
    public void Exportar_SobreUnArchivoExistente_LoReemplaza()
    {
        File.WriteAllText(Archivo, "viejo");
        ExportarJardin(SqliteGardenStore.NuevaLlave());
        Assert.False(SqliteGardenStore.EstaEnClaro(Archivo));
        Assert.NotEqual("viejo", File.ReadAllText(Archivo));
    }

    [Fact]
    public void BaseEnClaro_NoSeAceptaComoCopia()
    {
        // Una copia siempre va cifrada: un SQLite sin cifrar (hecho por cualquiera) no se importa.
        using (var claro = new SQLite.SQLiteConnection(Archivo)) claro.Execute("CREATE TABLE x (a)");
        Assert.Throws<ContrasenaIncorrectaException>(() => Respaldo.Preparar(Archivo, Contrasena, Base, SqliteGardenStore.NuevaLlave()));
    }

    [Fact]
    public void ArchivoInexistente_NoSeCreaVacio()
    {
        Assert.Throws<FileNotFoundException>(() => Respaldo.Preparar(Archivo, Contrasena, Base, SqliteGardenStore.NuevaLlave()));
        Assert.False(File.Exists(Archivo));
    }

    [Theory]
    [InlineData("UPDATE Habitos SET Id = 'no-es-un-guid'")]
    [InlineData("UPDATE Jardineros SET Id = 'no-es-un-guid'")]
    [InlineData("UPDATE Jardineros SET Telefono = '*2767*3855#'")]
    [InlineData("UPDATE Jardineros SET Nombre = ''")]
    [InlineData("UPDATE Diario SET Animo = 99")]
    [InlineData("UPDATE Habitos SET UltimoDiaEvaluado = 3652058")] // 9999-12-31: AvanceDiario desbordaría en cada Sincronizar
    [InlineData("UPDATE Habitos SET InicioRacha = 0")]
    [InlineData("UPDATE Habitos SET DiasDeCheat = 127")]           // 7 días libres por semana
    public void CopiaConFilasInvalidas_SeRechazaSinDejarRastro(string sql)
    {
        // Una copia armada a mano puede pasar la contraseña y la revisión de integridad con filas que la app nunca escribiría.
        ExportarJardin(SqliteGardenStore.NuevaLlave());
        using (var copia = new SQLite.SQLiteConnection(new SQLite.SQLiteConnectionString(Archivo, true, key: Contrasena))) copia.Execute(sql);
        File.Delete(Base);

        Assert.Throws<InvalidDataException>(() => Respaldo.Preparar(Archivo, Contrasena, Base, SqliteGardenStore.NuevaLlave()));
        Assert.False(File.Exists(Base + ".importada"));
    }

    [Theory]
    [InlineData("CREATE TRIGGER t AFTER INSERT ON Diario BEGIN DELETE FROM Diario; END")]
    [InlineData("CREATE VIEW v AS SELECT 1")]
    public void CopiaConTriggerOVista_SeRechaza(string sql)
    {
        // La app nunca crea triggers ni vistas: una copia que los trae fue armada a mano (archivo malicioso).
        ExportarJardin(SqliteGardenStore.NuevaLlave());
        using (var copia = new SQLite.SQLiteConnection(new SQLite.SQLiteConnectionString(Archivo, true, key: Contrasena))) copia.Execute(sql);
        File.Delete(Base);

        Assert.Throws<InvalidDataException>(() => Respaldo.Preparar(Archivo, Contrasena, Base, SqliteGardenStore.NuevaLlave()));
        Assert.False(File.Exists(Base + ".importada"));
    }

    [Fact]
    public void Instalar_SiNoPuedePonerLaCopia_DevuelveLaBaseActual()
    {
        string llave = SqliteGardenStore.NuevaLlave();
        using (var store = new SqliteGardenStore(Base, llave: llave)) store.Guardar(Registro());

        Assert.ThrowsAny<IOException>(() => Respaldo.Instalar(Path.Combine(_dir, "no-existe.importada"), Base));

        using var otra = new SqliteGardenStore(Base, llave: llave);
        Assert.Single(otra.Cargar());
    }

    [Theory]
    [InlineData("contrasena12")]
    [InlineData("Contraseña2024")]
    [InlineData("password123")]
    [InlineData("Qwerty123456")]
    [InlineData("1234567890ab")]
    [InlineData("iloveyou2024!")]
    public void ProblemaContrasena_ComunesConNumeros_SeRechazan(string c) =>
        Assert.NotNull(Respaldo.ProblemaContrasena(c));

    [Fact]
    public void ProblemaContrasena_PideAlMenos12_YAceptaUnaFrase()
    {
        Assert.NotNull(Respaldo.ProblemaContrasena("girasol may")); // 11
        Assert.Null(Respaldo.ProblemaContrasena("girasol de mayo 7"));
        Assert.Null(Respaldo.ProblemaContrasena("girasol mayos")); // 13, no es una contraseña común
    }

    [Fact]
    public void Preparar_CopiaConTablasAjenas_SeRechaza()
    {
        ExportarJardin(SqliteGardenStore.NuevaLlave());
        using (var c = new SQLite.SQLiteConnection(new SQLite.SQLiteConnectionString(Archivo, SQLite.SQLiteOpenFlags.ReadWrite, true, key: Contrasena)))
            c.Execute("CREATE TABLE Relleno (x BLOB)");

        Assert.Throws<InvalidDataException>(() => Respaldo.Preparar(Archivo, Contrasena, Base, SqliteGardenStore.NuevaLlave()));
        Assert.False(File.Exists(Base + ".importada"));
    }

    [Fact]
    public void Preparar_NoModificaElArchivoDeLaCopia()
    {
        ExportarJardin(SqliteGardenStore.NuevaLlave());
        var antes = System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(Archivo));

        Respaldo.Preparar(Archivo, Contrasena, Base, SqliteGardenStore.NuevaLlave());

        Assert.Equal(antes, System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(Archivo)));
    }

    [Fact]
    public void UnaCopiaRealCabeEnElLimite() // el tope es chico a propósito: una copia pesa pocos MB
    {
        ExportarJardin(SqliteGardenStore.NuevaLlave());
        Assert.True(new FileInfo(Archivo).Length < Respaldo.MaximoBytes / 10);
        Assert.True(Respaldo.MaximoBytes <= 20L * 1024 * 1024);
    }
}
