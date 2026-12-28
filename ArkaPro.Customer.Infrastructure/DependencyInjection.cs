using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ArkaPro.Customer.Application.Interfaces;
using ArkaPro.Customer.Domain.Interfaces;
using ArkaPro.Customer.Infrastructure.Caching;
using ArkaPro.Customer.Infrastructure.Internal;
using ArkaPro.Customer.Infrastructure.Manager;
using ArkaPro.Customer.Infrastructure.Peers;
using ArkaPro.Customer.Infrastructure.Persistence;
using ArkaPro.Customer.Infrastructure.Persistence.Import;
using ArkaPro.Customer.Infrastructure.Repositories;
using ArkaPro.Customer.Infrastructure.Settings;
using ArkaPro.Customer.Infrastructure.Storage;

namespace ArkaPro.Customer.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionString 'DefaultConnection' não configurada.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.EnableRetryOnFailure(3)));
        services.AddScoped<MainDatabaseImporter>();

        // Foto de perfil
        services.Configure<CloudflareR2Settings>(configuration.GetSection("CloudflareR2"));
        services.AddSingleton<IStorageService, CloudflareR2StorageService>();

        // Cache (Redis). Desligado ou sem connection string → NoOp: leituras vão direto ao banco.
        // O prefixo é o MESMO nos serviços Customer, Order e Business: versões por empresa e chaves
        // de sessão/perfil são compartilhadas, então uma mudança num serviço invalida os outros.
        services.Configure<RedisSettings>(configuration.GetSection("Redis"));
        var redis = configuration.GetSection("Redis").Get<RedisSettings>() ?? new RedisSettings();
        if (redis.Enabled && !string.IsNullOrWhiteSpace(redis.ConnectionString))
            services.AddSingleton<RedisCacheService>();
        else
            services.AddSingleton<NoOpCacheService>();
        services.AddSingleton<ICacheService>(sp => (ICacheService?)sp.GetService<RedisCacheService>() ?? sp.GetRequiredService<NoOpCacheService>());
        services.AddSingleton<ICacheHealth>(sp => (ICacheHealth)sp.GetRequiredService<ICacheService>());

        // Assinatura obrigatória (painel de gerenciamento, rede interna)
        services.Configure<ManagerSettings>(configuration.GetSection("Manager"));
        var manager = configuration.GetSection("Manager").Get<ManagerSettings>() ?? new ManagerSettings();
        services.AddHttpClient<ISubscriptionGate, ManagerSubscriptionGate>(http =>
        {
            if (!string.IsNullOrWhiteSpace(manager.BaseUrl))
                http.BaseAddress = new Uri(manager.BaseUrl.TrimEnd('/') + "/");
            http.Timeout = TimeSpan.FromSeconds(40);
        });
        services.AddSingleton<IManagerLinkStatus, ManagerLinkStatus>();
        // Recursos e módulos ligados (Clientes só com algum módulo que usa clientes)
        services.AddHttpClient<IFeatureGate, ManagerFeatureGate>(http =>
        {
            if (!string.IsNullOrWhiteSpace(manager.BaseUrl))
                http.BaseAddress = new Uri(manager.BaseUrl.TrimEnd('/') + "/");
            http.Timeout = TimeSpan.FromSeconds(3);
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IPersonRepository, PersonRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();

        // Rotas internas (Business, Order e Financial)
        services.AddScoped<UserProvisioning>();
        services.AddScoped<ClientDirectory>();
        services.AddScoped<CustomerPurge>();
        services.AddScoped<UserLifecycle>();

        // ArkaPro.Business.Api: unidade → empresa e unidades do usuário (sessão)
        services.Configure<PeerSettings>("Business", configuration.GetSection("Business"));
        services.AddHttpClient<IBusinessDirectory, BusinessDirectoryClient>(http =>
        {
            var url = configuration["Business:BaseUrl"];
            if (!string.IsNullOrWhiteSpace(url)) http.BaseAddress = new Uri(url.TrimEnd('/') + "/");
            http.Timeout = TimeSpan.FromSeconds(15);
        });

        return services;
    }
}
