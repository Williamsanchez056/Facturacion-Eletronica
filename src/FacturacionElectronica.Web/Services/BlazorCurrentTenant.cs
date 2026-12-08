using System.Security.Claims;
using FacturacionElectronica.Application.Abstractions;
using FacturacionElectronica.Application.Security;
using Microsoft.AspNetCore.Components.Authorization;

namespace FacturacionElectronica.Web.Services;

public sealed class BlazorCurrentTenant(
    AuthenticationStateProvider authenticationStateProvider) : ICurrentTenant
{
    public Guid? EmpresaId { get; private set; }

    public bool EsAdministradorPlataforma { get; private set; }

    public bool EstaInicializado { get; private set; }

    public async ValueTask InicializarAsync(CancellationToken cancellationToken = default)
    {
        var state = await authenticationStateProvider.GetAuthenticationStateAsync();
        var user = state.User;

        if (user.Identity?.IsAuthenticated != true)
        {
            EmpresaId = null;
            EsAdministradorPlataforma = false;
            EstaInicializado = true;
            return;
        }

        EsAdministradorPlataforma = user.IsInRole(RolesSistema.SuperAdministrador);

        var empresaClaim = user.FindFirstValue(ClaimsSistema.EmpresaId);
        EmpresaId = Guid.TryParse(empresaClaim, out var empresaId)
            ? empresaId
            : null;

        EstaInicializado = true;
    }
}
