using System.Net;
using System.Net.Http.Json;
using MiniCommerce.Application.DTOs;
using MiniCommerce.Domain.Enums;

namespace MiniCommerce.IntegrationTests;

public class CuponsControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public CuponsControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Post_Criar_ComoAdmin_DeveNormalizarCodigo()
    {
        using var admin = await TestData.AdminLogadoAsync(_factory);
        var codigo = $"natal{Guid.NewGuid().ToString("N")[..6]}";

        var response = await admin.PostAsJsonAsync("/api/cupons", new CriarCupomDto
        {
            Codigo = codigo,
            Tipo = TipoDescontoCupom.Percentual,
            Valor = 15m
        }, TestData.Json);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var cupom = await response.LerAsync<CupomDto>();
        Assert.Equal(codigo.ToUpperInvariant(), cupom.Codigo);
        Assert.Equal("Percentual", cupom.Tipo);
    }

    [Fact]
    public async Task Post_Criar_ComCodigoDuplicado_DeveRetornar400()
    {
        var codigo = await TestData.CriarCupomAsync(_factory, TipoDescontoCupom.ValorFixo, 10m);
        using var admin = await TestData.AdminLogadoAsync(_factory);

        var response = await admin.PostAsJsonAsync("/api/cupons", new CriarCupomDto
        {
            Codigo = codigo,
            Tipo = TipoDescontoCupom.ValorFixo,
            Valor = 5m
        }, TestData.Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_Listar_ComoCliente_DeveRetornar403()
    {
        using var cliente = await TestData.ClienteLogadoAsync(_factory);

        var response = await cliente.GetAsync("/api/cupons");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Get_Validar_CupomValido_DeveRetornarDesconto()
    {
        var codigo = await TestData.CriarCupomAsync(_factory, TipoDescontoCupom.Percentual, 10m);
        using var cliente = await TestData.ClienteLogadoAsync(_factory);

        var resultado = await (await cliente.GetAsync($"/api/cupons/{codigo}/validar?subtotal=250")).LerAsync<ValidacaoCupomDto>();

        Assert.True(resultado.Valido);
        Assert.Equal(25m, resultado.Desconto);
    }

    [Fact]
    public async Task Get_Validar_CupomDesativado_DeveRetornarInvalidoComMotivo()
    {
        var codigo = await TestData.CriarCupomAsync(_factory, TipoDescontoCupom.ValorFixo, 10m);
        using var admin = await TestData.AdminLogadoAsync(_factory);
        var cupons = await (await admin.GetAsync("/api/cupons")).LerAsync<List<CupomDto>>();
        var id = cupons.Single(c => c.Codigo == codigo).Id;
        await admin.PatchAsync($"/api/cupons/{id}/desativar", null);

        var resultado = await (await admin.GetAsync($"/api/cupons/{codigo}/validar?subtotal=100")).LerAsync<ValidacaoCupomDto>();

        Assert.False(resultado.Valido);
        Assert.Equal("Cupom inativo.", resultado.Mensagem);
    }
}
