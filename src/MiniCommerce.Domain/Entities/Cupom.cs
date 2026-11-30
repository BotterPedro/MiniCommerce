using MiniCommerce.Domain.Enums;

namespace MiniCommerce.Domain.Entities;

public class Cupom
{
    public Guid Id { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public TipoDescontoCupom Tipo { get; private set; }
    public decimal Valor { get; private set; }
    public decimal? ValorMinimoPedido { get; private set; }
    public int? UsosMaximos { get; private set; }
    public int UsosAtuais { get; private set; }
    public DateTime? ValidadeInicio { get; private set; }
    public DateTime? ValidadeFim { get; private set; }
    public bool Ativo { get; private set; }
    public DateTime CriadoEm { get; private set; }

    private Cupom() { }

    public Cupom(
        string codigo,
        TipoDescontoCupom tipo,
        decimal valor,
        decimal? valorMinimoPedido = null,
        int? usosMaximos = null,
        DateTime? validadeInicio = null,
        DateTime? validadeFim = null)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("Código é obrigatório.", nameof(codigo));

        if (valor <= 0)
            throw new ArgumentException("Valor do desconto deve ser positivo.", nameof(valor));

        if (tipo == TipoDescontoCupom.Percentual && (valor <= 0 || valor > 100))
            throw new ArgumentException("Percentual deve estar entre 0 e 100.", nameof(valor));

        if (usosMaximos.HasValue && usosMaximos.Value <= 0)
            throw new ArgumentException("Usos máximos deve ser positivo.", nameof(usosMaximos));

        if (validadeInicio.HasValue && validadeFim.HasValue && validadeFim < validadeInicio)
            throw new ArgumentException("Data de fim não pode ser anterior à de início.");

        Id = Guid.NewGuid();
        Codigo = codigo.Trim().ToUpperInvariant();
        Tipo = tipo;
        Valor = valor;
        ValorMinimoPedido = valorMinimoPedido;
        UsosMaximos = usosMaximos;
        ValidadeInicio = validadeInicio;
        ValidadeFim = validadeFim;
        Ativo = true;
        UsosAtuais = 0;
        CriadoEm = DateTime.UtcNow;
    }

    public void Ativar() => Ativo = true;
    public void Desativar() => Ativo = false;

    public bool EhValido(DateTime? quando = null, decimal? subtotal = null)
    {
        var agora = quando ?? DateTime.UtcNow;

        if (!Ativo) return false;
        if (ValidadeInicio.HasValue && agora < ValidadeInicio.Value) return false;
        if (ValidadeFim.HasValue && agora > ValidadeFim.Value) return false;
        if (UsosMaximos.HasValue && UsosAtuais >= UsosMaximos.Value) return false;
        if (ValorMinimoPedido.HasValue && subtotal.HasValue && subtotal.Value < ValorMinimoPedido.Value) return false;

        return true;
    }

    public decimal CalcularDesconto(decimal subtotal)
    {
        if (subtotal <= 0) return 0;

        var desconto = Tipo switch
        {
            TipoDescontoCupom.Percentual => subtotal * (Valor / 100m),
            TipoDescontoCupom.ValorFixo => Valor,
            _ => 0
        };

        return Math.Round(Math.Min(desconto, subtotal), 2, MidpointRounding.AwayFromZero);
    }

    public void RegistrarUso()
    {
        if (!EhValido())
            throw new InvalidOperationException("Cupom não está mais válido.");

        UsosAtuais++;
    }
}