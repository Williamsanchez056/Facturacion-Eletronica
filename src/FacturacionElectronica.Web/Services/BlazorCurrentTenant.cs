using System.Security.Claims;
using FacturacionElectronica.Application.Abstractions;
using FacturacionElectronica.Application.Security;
using Microsoft.AspNetCore.Components.Authorization;

namespace FacturacionElectronica.Web.Services;

public sealed class BlazorCurrentTenant : ICurrentTenant, IDisposable
{
    private readonly AuthenticationStateProvider authenticationStateProvider;
    private readonly ILogger<BlazorCurrentTenant> logger;

    public BlazorCurrentTenant(
        AuthenticationStateProvider authenticationStateProvider,
        ILogger<BlazorCurrentTenant> logger)
    {
        this.authenticationStateProvider = authenticationStateProvider;
        this.logger = logger;

        this.authenticationStateProvider.AuthenticationStateChanged +=
            OnAuthenticationStateChanged;
    }

    public Guid? EmpresaId { get; private set; }

    public bool EsAdministradorPlataforma { get; private set; }

    public bool EstaInicializado { get; private set; }

    public async ValueTask InicializarAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var state = await authenticationStateProvider.GetAuthenticationStateAsync();
        ActualizarDesde(state.User);
    }

    private void OnAuthenticationStateChanged(Task<AuthenticationState> authenticationStateTask)
    {
        _ = ActualizarDesdeAsync(authenticationStateTask);
    }

    private async Task ActualizarDesdeAsync(Task<AuthenticationState> authenticationStateTask)
    {
        try
        {
            var state = await authenticationStateTask;
            ActualizarDesde(state.User);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "No se pudo actualizar el contexto empresarial despues de un cambio de autenticacion.");

            LimpiarContexto();
        }
    }

    private void ActualizarDesde(ClaimsPrincipal user)
    {
        if (user.Identity?.IsAuthenticated != true)
        {
            LimpiarContexto();
            return;
        }

        EsAdministradorPlataforma = user.IsInRole(RolesSistema.SuperAdministrador);

        var empresaClaim = user.FindFirstValue(ClaimsSistema.EmpresaId);
        EmpresaId = Guid.TryParse(empresaClaim, out var empresaId)
            ? empresaId
            : null;

        EstaInicializado = true;
    }

    private void LimpiarContexto()
    {
        EmpresaId = null;
        EsAdministradorPlataforma = false;
        EstaInicializado = true;
    }

    public void Dispose()
    {
        authenticationStateProvider.AuthenticationStateChanged -=
            OnAuthenticationStateChanged;
    }
}
