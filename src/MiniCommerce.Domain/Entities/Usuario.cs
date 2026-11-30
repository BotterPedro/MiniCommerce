using MiniCommerce.Domain.Enums;

namespace MiniCommerce.Domain.Entities;

public class Usuario
{
    public Guid Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string SenhaHash { get; private set; } = string.Empty;
    public RoleUsuario Role { get; private set; }
    public DateTime CriadoEm { get; private set; }

    private Usuario() { }

    public Usuario(string nome, string email, string senhaHash, RoleUsuario role = RoleUsuario.Cliente)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome é obrigatório.", nameof(nome));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("E-mail é obrigatório.", nameof(email));

        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new ArgumentException("Hash de senha é obrigatório.", nameof(senhaHash));

        Id = Guid.NewGuid();
        Nome = nome.Trim();
        Email = email.Trim().ToLowerInvariant();
        SenhaHash = senhaHash;
        Role = role;
        CriadoEm = DateTime.UtcNow;
    }

    public void DefinirSenha(string senhaHash)
    {
        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new ArgumentException("Hash de senha é obrigatório.", nameof(senhaHash));

        SenhaHash = senhaHash;
    }

    public void AtualizarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome é obrigatório.", nameof(nome));

        Nome = nome.Trim();
    }

    public void TornarAdmin() => Role = RoleUsuario.Admin;
    public void TornarCliente() => Role = RoleUsuario.Cliente;

    public bool EhAdmin() => Role == RoleUsuario.Admin;
}