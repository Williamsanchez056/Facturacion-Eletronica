using System.Security.Claims;
using FacturacionElectronica.Application.Security;
using FacturacionElectronica.Domain.Enums;
using FacturacionElectronica.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FacturacionElectronica.Infrastructure.Security;

public sealed class UsuarioClaimsPrincipalFactory(
    UserManager<UsuarioSistema> userManager,
    RoleManager<RolSistema> roleManager,
    IOptions<IdentityOptions> options,
    ApplicationDbContext dbContext)
    : UserClaimsPrincipalFactory<UsuarioSistema, RolSistema>(
        userManager,
        roleManager,
        options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(UsuarioSistema user)
    {
        var identity = await base.GenerateClaimsAsync(user);

        var memberships = await dbContext.UsuariosEmpresas
            .IgnoreQueryFilters()
            .Where(membership =>
                membership.UsuarioId == user.Id &&
                membership.Activo &&
                membership.Empresa != null &&
                membership.Empresa.Estado == EstadoEmpresa.Activa)
            .OrderBy(membership => membership.AsignadoUtc)
            .ThenBy(membership => membership.EmpresaId)
            .Select(membership => new
            {
                membership.EmpresaId,
                membership.Rol
            })
            .ToListAsync();

        var selectedMembership = user.EmpresaActivaId.HasValue
            ? memberships.FirstOrDefault(membership => membership.EmpresaId == user.EmpresaActivaId.Value)
            : null;

        selectedMembership ??= memberships.FirstOrDefault();

        if (selectedMembership is null)
        {
            return identity;
        }

        identity.AddClaim(new Claim(
            ClaimsSistema.EmpresaId,
            selectedMembership.EmpresaId.ToString()));

        identity.AddClaim(new Claim(
            ClaimsSistema.RolEmpresa,
            selectedMembership.Rol.ToString()));

        var roleName = selectedMembership.Rol switch
        {
            RolEmpresa.Administrador => RolesSistema.AdministradorEmpresa,
            RolEmpresa.Contador => RolesSistema.Contador,
            RolEmpresa.Facturador => RolesSistema.Facturador,
            RolEmpresa.Consulta => RolesSistema.Consulta,
            RolEmpresa.Auditor => RolesSistema.Auditor,
            _ => null
        };

        if (!string.IsNullOrWhiteSpace(roleName))
        {
            identity.AddClaim(new Claim(ClaimTypes.Role, roleName));
        }

        return identity;
    }
}
