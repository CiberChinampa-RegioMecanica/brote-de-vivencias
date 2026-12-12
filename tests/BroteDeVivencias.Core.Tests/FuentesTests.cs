using BroteDeVivencias.Core;

namespace BroteDeVivencias.Core.Tests;

public sealed class FuentesTests
{
    [Fact]
    public void HayFuentes_ParaCadaTemaQueLaAppAfirma() => Assert.True(CatalogoFuentes.Todas.Count >= 15);

    [Fact]
    public void CadaFuente_EsHttpsDeUnaInstitucionConfiable()
    {
        foreach (var f in CatalogoFuentes.Todas)
            Assert.True(CatalogoFuentes.EsConfiable(f.Url), $"{f.Titulo}: {f.Url}");
    }

    [Fact]
    public void CadaFuente_TieneTodosSusCampos_SinRepetirse()
    {
        foreach (var f in CatalogoFuentes.Todas)
            Assert.All([f.Tema, f.Institucion, f.Titulo, f.Url, f.Respalda], t => Assert.False(string.IsNullOrWhiteSpace(t)));
        Assert.Equal(CatalogoFuentes.Todas.Count, CatalogoFuentes.Todas.Select(f => f.Url).Distinct().Count());
    }

    [Theory]
    [InlineData("http://www.nih.gov/x", false)]
    [InlineData("https://blog.ejemplo.com/salud", false)]
    [InlineData("https://nih.gov.malo.com/x", false)]
    [InlineData("https://pmc.ncbi.nlm.nih.gov/articles/PMC3767415/", true)]
    [InlineData("https://www.who.int/news-room/fact-sheets", true)]
    public void EsConfiable_SoloHttpsYDominiosPermitidos(string url, bool esperado) =>
        Assert.Equal(esperado, CatalogoFuentes.EsConfiable(url));
}

public class AvisoProfesionalTests
{
    [Fact]
    public void Aviso_DiceQueNoSustituyeAyudaProfesional_YDaLosNumeros()
    {
        Assert.Contains("no sustituye", LineasDeAyuda.AvisoProfesional);
        Assert.Contains(LineasDeAyuda.LineaDeLaVida, LineasDeAyuda.AvisoProfesional);
        Assert.Contains(LineasDeAyuda.Emergencias, LineasDeAyuda.AvisoProfesional);
    }
}
