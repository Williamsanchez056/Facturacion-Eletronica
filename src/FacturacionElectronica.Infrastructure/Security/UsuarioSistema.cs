using FacturacionElectronica.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace FacturacionElectronica.Infrastructure.Security;

public sealed class UsuarioSistema : IdentityUser<Guid>
{
    public Guid? EmpresaActivaId { get; set; }
    public ICollection<UsuarioEmpresa> Empresas { get; set; } = new List<UsuarioEmpresa>();
}
