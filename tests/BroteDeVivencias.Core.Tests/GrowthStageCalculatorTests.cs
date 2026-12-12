using BroteDeVivencias.Core;

namespace BroteDeVivencias.Core.Tests;

public class GrowthStageCalculatorTests
{
    private sealed class RelojManual(DateTimeOffset inicio) : TimeProvider
    {
        public DateTimeOffset Ahora { get; set; } = inicio;
        public override DateTimeOffset GetUtcNow() => Ahora;
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
    }

    private static readonly DateOnly Inicio = new(2026, 1, 1);

    [Theory]
    [InlineData(0, GrowthStage.Semilla)]
    [InlineData(1, GrowthStage.Brote)]
    [InlineData(2, GrowthStage.Brote)]
    [InlineData(3, GrowthStage.Arbusto)]
    [InlineData(4, GrowthStage.Arbusto)]
    [InlineData(5, GrowthStage.ArbolJoven)]
    [InlineData(6, GrowthStage.ArbolJoven)]
    [InlineData(7, GrowthStage.Flor)]
    [InlineData(29, GrowthStage.Flor)]
    [InlineData(30, GrowthStage.FrutaInmadura)]
    [InlineData(179, GrowthStage.FrutaInmadura)]
    [InlineData(180, GrowthStage.FrutaComestible)]
    [InlineData(364, GrowthStage.FrutaComestible)]
    [InlineData(365, GrowthStage.FrutaLegendaria)]
    [InlineData(5000, GrowthStage.FrutaLegendaria)]
    public void EtapaParaDias_RespetaUmbrales(int dias, GrowthStage esperada)
    {
        Assert.Equal(esperada, GrowthStageCalculator.EtapaParaDias(dias));
    }

    [Fact]
    public void CalcularEtapa_UsaDiasDeCrecimientoNoElCalendario()
    {
        var reloj = new RelojManual(new DateTimeOffset(2026, 1, 1, 10, 0, 0, TimeSpan.Zero));
        var calc = new GrowthStageCalculator(reloj);
        var habito = new Habit
        {
            Categoria = MalHabito.Cigarro,
            EspecieDeArbol = "Manzano",
            Tipo = HabitType.AbstinenciaTotal,
            FechaDeInicioRachaActual = Inicio,
        };

        reloj.Ahora = reloj.Ahora.AddDays(30);
        Assert.Equal(GrowthStage.Semilla, calc.CalcularEtapa(habito));

        habito.DiasDeCrecimiento = 7;
        Assert.Equal(GrowthStage.Flor, calc.CalcularEtapa(habito));
    }
}
