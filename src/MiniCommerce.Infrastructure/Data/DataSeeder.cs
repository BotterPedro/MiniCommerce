using Microsoft.EntityFrameworkCore;
using MiniCommerce.Domain.Entities;
using MiniCommerce.Domain.Enums;

namespace MiniCommerce.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Usuarios.AnyAsync())
            return; 
        var admin = new Usuario(
            "Administrador",
            "admin@minicommerce.com",
            BCrypt.Net.BCrypt.HashPassword("admin123"),
            RoleUsuario.Admin);

        var cliente1 = new Usuario(
            "Pedro Botter",
            "pedro@minicommerce.com",
            BCrypt.Net.BCrypt.HashPassword("cliente123"),
            RoleUsuario.Cliente);

        var cliente2 = new Usuario(
            "Maria Silva",
            "maria@minicommerce.com",
            BCrypt.Net.BCrypt.HashPassword("cliente123"),
            RoleUsuario.Cliente);

        var cliente3 = new Usuario(
            "João Santos",
            "joao@minicommerce.com",
            BCrypt.Net.BCrypt.HashPassword("cliente123"),
            RoleUsuario.Cliente);

        context.Usuarios.AddRange(admin, cliente1, cliente2, cliente3);
        var eletronicos = new Categoria("Eletrônicos");
        var livros = new Categoria("Livros");
        var roupas = new Categoria("Roupas");
        var esportes = new Categoria("Esportes");
        var casa = new Categoria("Casa e Decoração");

        context.Categorias.AddRange(eletronicos, livros, roupas, esportes, casa);
        var produtos = new List<Produto>
        {
            new("Notebook Dell XPS 15", "Notebook com processador i7, 16GB RAM, SSD 512GB", 8999.00m, 10, eletronicos.Id),
            new("Mouse Logitech MX Master 3", "Mouse sem fio ergonômico para produtividade", 449.90m, 50, eletronicos.Id),
            new("Teclado Mecânico Keychron K2", "Teclado mecânico Bluetooth 75%", 599.00m, 30, eletronicos.Id),
            new("Monitor LG UltraWide 34\"", "Monitor ultrawide 34 polegadas IPS 144Hz", 3499.00m, 15, eletronicos.Id),
            new("Clean Code", "Robert C. Martin - Habilidades práticas de software", 89.90m, 100, livros.Id),
            new("Domain-Driven Design", "Eric Evans - Ataque ao coração do software", 129.90m, 80, livros.Id),
            new("Refactoring", "Martin Fowler - Melhorando o design de código existente", 149.90m, 60, livros.Id),
            new("Camiseta Básica Preta", "Camiseta 100% algodão, corte tradicional", 49.90m, 200, roupas.Id),
            new("Calça Jeans Slim", "Calça jeans masculina corte slim fit", 199.90m, 100, roupas.Id),
            new("Tênis Casual Branco", "Tênis casual unissex em couro sintético", 299.90m, 80, roupas.Id),
            new("Bicicleta MTB Aro 29", "Bicicleta mountain bike 21 marchas", 1899.00m, 20, esportes.Id),
            new("Kit Halteres 20kg", "Par de halteres ajustáveis com anilhas", 399.00m, 40, esportes.Id),
            new("Tapete de Yoga Premium", "Tapete antiderrapante 6mm", 89.90m, 150, esportes.Id),
            new("Luminária de Mesa LED", "Luminária articulada com 3 tons de luz", 149.90m, 70, casa.Id),
            new("Jogo de Panelas Antiaderente", "Conjunto 5 peças antiaderente", 299.90m, 30, casa.Id)
        };

        context.Produtos.AddRange(produtos);
        var cupom1 = new Cupom(
            "BEMVINDO10",
            TipoDescontoCupom.Percentual,
            10,
            valorMinimoPedido: 100,
            usosMaximos: 1000,
            validadeFim: DateTime.UtcNow.AddMonths(6));

        var cupom2 = new Cupom(
            "BLACK50",
            TipoDescontoCupom.ValorFixo,
            50,
            valorMinimoPedido: 300,
            usosMaximos: 100,
            validadeFim: DateTime.UtcNow.AddMonths(3));

        context.Cupons.AddRange(cupom1, cupom2);
        await context.SaveChangesAsync();
    }
}