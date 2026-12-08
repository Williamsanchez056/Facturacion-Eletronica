using FacturacionElectronica.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FacturacionElectronica.Infrastructure.Persistence;

public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var webProjectPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "src",
            "FacturacionElectronica.Web");

        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(typeof(ApplicationDbContextFactory).Assembly, optional: true)
            .Build();

        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Configura ConnectionStrings:DefaultConnection mediante User Secrets o una variable de entorno antes de crear migraciones.");
        }

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new ApplicationDbContext(options, new DesignTimeTenant());
    }

    private sealed class DesignTimeTenant : ICurrentTenant
    {
        public Guid? EmpresaId => null;
        public bool EsAdministradorPlataforma => false;
        public bool EstaInicializado => true;

        public ValueTask InicializarAsync(CancellationToken cancellationToken = default)
            => ValueTask.CompletedTask;
    }
}
