using BroteDeVivencias.Core;

namespace BroteDeVivencias.Core.Tests;

public sealed class BasesApartadasTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("jardin-apartadas-").FullName;
    private string Base => Path.Combine(_dir, "jardin.db3");

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private void Crear(params string[] nombres)
    {
        foreach (var n in nombres) File.WriteAllText(Path.Combine(_dir, n), "datos " + n);
    }

    [Fact]
    public void Listar_SoloLoApartado_NuncaLaBaseVivaNiOtrosArchivos()
    {
        Crear("jardin.db3", "jardin.db3-wal", "otro.txt", "jardin.db3.ilegible-20261201", "jardin.db3.ilegible-20261201-wal",
            "jardin.db3.antes-de-importar-20261202", "jardin.db3.importada");

        var lista = BasesApartadas.Listar(Base).Select(Path.GetFileName).Order().ToList();

        Assert.Equal(["jardin.db3.antes-de-importar-20261202", "jardin.db3.ilegible-20261201", "jardin.db3.ilegible-20261201-wal"], lista);
    }

    [Fact]
    public void Borrar_QuitaLoApartado_YDejaLaBaseViva()
    {
        Crear("jardin.db3", "jardin.db3-wal", "jardin.db3.ilegible-20261201", "jardin.db3.antes-de-importar-20261202");

        var (archivos, bytes) = BasesApartadas.Borrar(Base);

        Assert.Equal(2, archivos);
        Assert.True(bytes > 0);
        Assert.Equal(["jardin.db3", "jardin.db3-wal"], Directory.GetFiles(_dir).Select(Path.GetFileName).Order());
        Assert.Equal("datos jardin.db3", File.ReadAllText(Base));
    }

    [Fact]
    public void Borrar_SinNadaApartado_NoHaceNada()
    {
        Crear("jardin.db3");
        Assert.Equal((0, 0L), BasesApartadas.Borrar(Base));
    }
}
