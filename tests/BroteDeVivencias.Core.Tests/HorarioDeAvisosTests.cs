using BroteDeVivencias.Core;

namespace BroteDeVivencias.Core.Tests;

public sealed class HorarioDeAvisosTests
{
    [Fact]
    public void Predeterminado_EsLas9YLas20()
    {
        var h = HorarioDeAvisos.Predeterminado;
        Assert.Equal(9 * 60, h.Manana);
        Assert.Equal(20 * 60, h.Tarde);
    }

    [Theory]
    [InlineData(540, 1200)]
    [InlineData(0, 1439)]
    [InlineData(null, 1200)]
    [InlineData(540, null)]
    [InlineData(null, null)]
    public void Serializar_YLeer_VuelvenIgual(int? manana, int? tarde)
    {
        var h = new HorarioDeAvisos(manana, tarde);
        Assert.Equal(h, HorarioDeAvisos.Leer(h.Serializar()));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("540")]
    [InlineData("540,1200,30")]
    [InlineData("1440,1200")]
    [InlineData("-5,1200")]
    [InlineData("abc,def")]
    [InlineData("9:00,20:00")]
    [InlineData("540;1200")]
    [InlineData("99999999999,1")]
    public void Leer_ConBasura_VuelveALosValoresDeSiempre(string? texto) =>
        Assert.Equal(HorarioDeAvisos.Predeterminado, HorarioDeAvisos.Leer(texto));

    [Fact]
    public void Serializar_ConUnValorFueraDeRango_LoGuardaApagado() =>
        Assert.Equal("-,-", new HorarioDeAvisos(5000, -1).Serializar());
}
