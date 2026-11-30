using Microsoft.EntityFrameworkCore;
using MiniCommerce.Domain.Entities;
using MiniCommerce.Domain.Enums;

namespace MiniCommerce.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Carrinho> Carrinhos => Set<Carrinho>();
    public DbSet<CarrinhoItem> CarrinhoItens => Set<CarrinhoItem>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<PedidoItem> PedidoItens => Set<PedidoItem>();
    public DbSet<Cupom> Cupons => Set<Cupom>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasKey(u => u.Id);

            e.Property(u => u.Id)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(u => u.Nome).IsRequired().HasMaxLength(100);
            e.Property(u => u.Email).IsRequired().HasMaxLength(200);
            e.Property(u => u.SenhaHash).IsRequired().HasMaxLength(500);

            e.Property(u => u.Role)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            e.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Categoria>(e =>
        {
            e.HasKey(c => c.Id);

            e.Property(c => c.Id)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(c => c.Nome).IsRequired().HasMaxLength(100);
            e.Property(c => c.Slug).IsRequired().HasMaxLength(100);

            e.HasIndex(c => c.Slug).IsUnique();
        });

        modelBuilder.Entity<Produto>(e =>
        {
            e.HasKey(p => p.Id);

            e.Property(p => p.Id)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(p => p.CategoriaId)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(p => p.Nome).IsRequired().HasMaxLength(200);
            e.Property(p => p.Descricao).HasMaxLength(2000);
            e.Property(p => p.Preco).HasPrecision(18, 2);
            e.Property(p => p.ImagemUrl).HasMaxLength(500);

            e.HasOne<Categoria>()
                .WithMany()
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(p => p.CategoriaId);
            e.HasIndex(p => p.Ativa);
        });

        modelBuilder.Entity<Carrinho>(e =>
        {
            e.HasKey(c => c.Id);

            e.Property(c => c.Id)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(c => c.UsuarioId)
                .HasConversion<string>()
                .HasColumnType("text");

            e.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasIndex(c => c.UsuarioId).IsUnique();

            e.HasMany(c => c.Itens)
                .WithOne()
                .HasForeignKey(i => i.CarrinhoId)
                .OnDelete(DeleteBehavior.Cascade);

            e.Navigation(c => c.Itens)
                .HasField("_itens")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<CarrinhoItem>(e =>
        {
            e.HasKey(i => i.Id);

            e.Property(i => i.Id)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(i => i.CarrinhoId)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(i => i.ProdutoId)
                .HasConversion<string>()
                .HasColumnType("text");

            e.HasOne<Produto>()
                .WithMany()
                .HasForeignKey(i => i.ProdutoId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(i => new { i.CarrinhoId, i.ProdutoId }).IsUnique();
        });

        modelBuilder.Entity<Pedido>(e =>
        {
            e.HasKey(p => p.Id);

            e.Property(p => p.Id)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(p => p.UsuarioId)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(p => p.CupomId)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(p => p.Numero).IsRequired().HasMaxLength(50);
            e.Property(p => p.CodigoCupom).HasMaxLength(50);

            e.Property(p => p.Subtotal).HasPrecision(18, 2);
            e.Property(p => p.Desconto).HasPrecision(18, 2);
            e.Property(p => p.Total).HasPrecision(18, 2);

            e.Property(p => p.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            e.HasIndex(p => p.Numero).IsUnique();
            e.HasIndex(p => p.UsuarioId);

            e.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasMany(p => p.Itens)
                .WithOne()
                .HasForeignKey(i => i.PedidoId)
                .OnDelete(DeleteBehavior.Cascade);

            e.Navigation(p => p.Itens)
                .HasField("_itens")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<PedidoItem>(e =>
        {
            e.HasKey(i => i.Id);

            e.Property(i => i.Id)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(i => i.PedidoId)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(i => i.ProdutoId)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(i => i.NomeProduto).IsRequired().HasMaxLength(200);
            e.Property(i => i.PrecoUnitario).HasPrecision(18, 2);

            e.Ignore(i => i.Subtotal);
        });

        modelBuilder.Entity<Cupom>(e =>
        {
            e.HasKey(c => c.Id);

            e.Property(c => c.Id)
                .HasConversion<string>()
                .HasColumnType("text");

            e.Property(c => c.Codigo).IsRequired().HasMaxLength(50);
            e.HasIndex(c => c.Codigo).IsUnique();

            e.Property(c => c.Tipo)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            e.Property(c => c.Valor).HasPrecision(18, 2);
            e.Property(c => c.ValorMinimoPedido).HasPrecision(18, 2);
        });

        base.OnModelCreating(modelBuilder);
    }
}