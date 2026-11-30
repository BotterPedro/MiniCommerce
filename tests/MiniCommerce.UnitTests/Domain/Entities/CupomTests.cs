using MiniCommerce.Domain.Entities;
using MiniCommerce.Domain.Enums;

namespace MiniCommerce.UnitTests.Domain.Entities;

public class CupomTests
{
    [Fact]
    public void Construtor_DeveNormalizarCodigoParaMaiusculas()
    {
        var cupom = new Cupom(" bemvindo10 ", TipoDescontoCupom.Percentual, 10m);

        Assert.Equal("BEMVINDO10", cupom.Codigo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Construtor_PercentualForaDoIntervalo_DeveLancarExcecao(decimal valor)
    {
        Assert.Throws<ArgumentException>(() => new Cupom("X", TipoDescontoCupom.Percentual, valor));
    }

    [Fact]
    public void Construtor_FimAntesDoInicio_DeveLancarExcecao()
    {
        var inicio = DateTime.UtcNow;

        Assert.Throws<ArgumentException>(() =>
            new Cupom("X", TipoDescontoCupom.ValorFixo, 10m, validadeInicio: inicio, validadeFim: inicio.AddDays(-1)));
    }

    [Fact]
    public void CalcularDesconto_Percentual_DeveAplicarPorcentagem()
    {
        var cupom = new Cupom("X", TipoDescontoCupom.Percentual, 15m);

        Assert.Equal(30m, cupom.CalcularDesconto(200m));
    }

    [Fact]
    public void CalcularDesconto_DeveArredondarParaCentavos()
    {
        var cupom = new Cupom("X", TipoDescontoCupom.Percentual, 10m);

        Assert.Equal(119.80m, cupom.CalcularDesconto(1198.00m));
        Assert.Equal("119.80", cupom.CalcularDesconto(1198.00m).ToString(System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(1.23m, cupom.CalcularDesconto(12.345m));
    }

    [Fact]
    public void CalcularDesconto_ValorFixoMaiorQueSubtotal_NaoDevePassarDoSubtotal()
    {
        var cupom = new Cupom("X", TipoDescontoCupom.ValorFixo, 50m);

        Assert.Equal(30m, cupom.CalcularDesconto(30m));
    }

    [Fact]
    public void EhValido_AbaixoDoValorMinimo_DeveSerFalso()
    {
        var cupom = new Cupom("X", TipoDescontoCupom.ValorFixo, 10m, valorMinimoPedido: 100m);

        Assert.False(cupom.EhValido(subtotal: 99.99m));
        Assert.True(cupom.EhValido(subtotal: 100m));
    }

    [Fact]
    public void EhValido_Expirado_DeveSerFalso()
    {
        var cupom = new Cupom("X", TipoDescontoCupom.ValorFixo, 10m,
            validadeInicio: DateTime.UtcNow.AddDays(-10), validadeFim: DateTime.UtcNow.AddDays(-1));

        Assert.False(cupom.EhValido());
    }

    [Fact]
    public void RegistrarUso_AposAtingirLimite_DeveLancarExcecao()
    {
        var cupom = new Cupom("X", TipoDescontoCupom.ValorFixo, 10m, usosMaximos: 1);
        cupom.RegistrarUso();

        Assert.False(cupom.EhValido());
        Assert.Throws<InvalidOperationException>(() => cupom.RegistrarUso());
    }

    [Fact]
    public void Desativar_DeveTornarCupomInvalido()
    {
        var cupom = new Cupom("X", TipoDescontoCupom.ValorFixo, 10m);

        cupom.Desativar();

        Assert.False(cupom.EhValido());
    }
}
