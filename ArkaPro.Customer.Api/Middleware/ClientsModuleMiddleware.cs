using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using ArkaPro.Customer.Application.Interfaces;

namespace ArkaPro.Customer.Api.Middleware;

/// <summary>
/// Clientes (app.clients) só existe com algum módulo ligado que usa clientes (Orçamento,
/// Financeiro…). Sem nenhum: /api/clients responde 403 { type: "module_disabled" }.
/// As rotas internas (Order, Financial) não passam por aqui.
/// </summary>
public class ClientsModuleMiddleware
{
    private readonly RequestDelegate _next;

    public ClientsModuleMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context, IFeatureGate features)
    {
        if (MustCheck(context, out var businessId)
            && !await features.IsEnabledAsync(businessId, FeatureKeys.Clients, context.RequestAborted))
        {
            context.Response.StatusCode  = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new
            {
                type = "module_disabled", module = FeatureKeys.Clients, status = 403,
                title = "Clientes não estão liberados: a sua organização não tem um módulo que usa clientes.",
            }, JsonSerializerOptions.Web), context.RequestAborted);
            return;
        }
        await _next(context);
    }

    private static bool MustCheck(HttpContext context, out Guid businessId)
    {
        businessId = Guid.Empty;
        if (context.User.Identity?.IsAuthenticated != true) return false;
        if (context.GetEndpoint()?.Metadata.GetMetadata<IAllowAnonymous>() is not null) return false;
        if (!context.Request.Path.StartsWithSegments("/api/clients", StringComparison.OrdinalIgnoreCase)) return false;
        return Guid.TryParse(context.User.FindFirstValue("business_id"), out businessId);
    }
}
