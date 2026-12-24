using ArkaPro.Customer.Domain.Common;

namespace ArkaPro.Customer.Application.UseCases.Clients.GetClients.Contracts;

/// <param name="Filter">Busca (nome ou telefone), período de cadastro e paginação. Nulo = lista completa.</param>
public record GetClientsQuery(Guid BusinessId, Guid OperationalUnitId, ListFilter? Filter = null);
