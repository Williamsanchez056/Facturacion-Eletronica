using FacturacionElectronica.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace FacturacionElectronica.Infrastructure.Security;

public sealed class UsuarioSistema : IdentityUser<Guid>
{
    public Guid? EmpresaId { get; set; }
    public Empresa? Empresa { get; set; }
}
