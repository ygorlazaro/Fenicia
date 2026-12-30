using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Fenicia.Common.Data.Contexts;
using Fenicia.Common.Data;

namespace Fenicia.Auth;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DefaultContext>
{
    public DefaultContext CreateDbContext(string[] args)
    {
        // When running from the solution root, the appsettings.json is in Fenicia.Common.API
        // When running from the Auth project, the appsettings.json is in ../Fenicia.Common.API
        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "Fenicia.Common.API");
        if (!File.Exists(Path.Combine(basePath, "appsettings.json")))
        {
            // Try from solution root
            basePath = Path.Combine(Directory.GetCurrentDirectory(), "Fenicia.Common.API");
        }
        
        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("Auth");
        
        var optionsBuilder = new DbContextOptionsBuilder<DefaultContext>();
        optionsBuilder.UseNpgsql(connectionString, b => b.MigrationsAssembly("Fenicia.Auth"));

        // Create a mock ICompanyContext for design-time
        var services = new ServiceCollection();
        services.AddSingleton<ICompanyContext>(new MockCompanyContext());
        var serviceProvider = services.BuildServiceProvider();

        return new DefaultContext(optionsBuilder.Options, serviceProvider.GetRequiredService<ICompanyContext>());
    }

    private sealed class MockCompanyContext : ICompanyContext
    {
        public Guid CompanyId => Guid.Empty;
        public Task<Guid?> GetSelectedCompanyIdAsync() => Task.FromResult<Guid?>(Guid.Empty);
        public Task<Guid?> GetUserIdAsync() => Task.FromResult<Guid?>(Guid.Empty);
        public Task<string?> GetTokenAsync() => Task.FromResult<string?>(null);
        public Task SetSelectedCompanyIdAsync(Guid? companyId) => Task.CompletedTask;
    }
}
