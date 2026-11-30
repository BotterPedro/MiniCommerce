using Microsoft.EntityFrameworkCore;
using MiniCommerce.Infrastructure.Data;

namespace MiniCommerce.UnitTests.Application.Services;

public static class DbContextFactoryHelper
{
    public static AppDbContext Criar()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }
}