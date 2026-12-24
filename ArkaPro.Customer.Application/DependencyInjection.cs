using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ArkaPro.Customer.Application.UseCases.Accounts.GetSession.Handlers;
using ArkaPro.Customer.Application.UseCases.Accounts.GetSession.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.DeactivateClient.Handlers;
using ArkaPro.Customer.Application.UseCases.Clients.DeactivateClient.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Handlers;
using ArkaPro.Customer.Application.UseCases.Clients.GetClientById.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.GetClients.Handlers;
using ArkaPro.Customer.Application.UseCases.Clients.GetClients.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Handlers;
using ArkaPro.Customer.Application.UseCases.Clients.RegisterClient.Interfaces;
using ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Handlers;
using ArkaPro.Customer.Application.UseCases.Clients.UpdateClient.Interfaces;
using ArkaPro.Customer.Application.UseCases.Profile.GetMyProfile.Handlers;
using ArkaPro.Customer.Application.UseCases.Profile.GetMyProfile.Interfaces;
using ArkaPro.Customer.Application.UseCases.Profile.RemoveProfilePhoto.Handlers;
using ArkaPro.Customer.Application.UseCases.Profile.RemoveProfilePhoto.Interfaces;
using ArkaPro.Customer.Application.UseCases.Profile.UpdateMyProfile.Handlers;
using ArkaPro.Customer.Application.UseCases.Profile.UpdateMyProfile.Interfaces;
using ArkaPro.Customer.Application.UseCases.Profile.UploadProfilePhoto.Handlers;
using ArkaPro.Customer.Application.UseCases.Profile.UploadProfilePhoto.Interfaces;

namespace ArkaPro.Customer.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Sessão do app, clientes e perfil do usuário logado
        services.AddScoped<IGetSessionHandler, GetSessionHandler>();
        services.AddScoped<IRegisterClientHandler, RegisterClientHandler>();
        services.AddScoped<IGetClientsHandler, GetClientsHandler>();
        services.AddScoped<IGetClientByIdHandler, GetClientByIdHandler>();
        services.AddScoped<IDeactivateClientHandler, DeactivateClientHandler>();
        services.AddScoped<IUpdateClientHandler, UpdateClientHandler>();
        services.AddScoped<IGetMyProfileHandler, GetMyProfileHandler>();
        services.AddScoped<IUpdateMyProfileHandler, UpdateMyProfileHandler>();
        services.AddScoped<IUploadProfilePhotoHandler, UploadProfilePhotoHandler>();
        services.AddScoped<IRemoveProfilePhotoHandler, RemoveProfilePhotoHandler>();

        // Cache: chaves e invalidação (a implementação do ICacheService vem da Infrastructure)
        services.AddSingleton<ArkaPro.Customer.Application.Caching.CacheKeys>();
        services.AddSingleton<ArkaPro.Customer.Application.Caching.ICacheInvalidator, ArkaPro.Customer.Application.Caching.CacheInvalidator>();

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        return services;
    }
}
