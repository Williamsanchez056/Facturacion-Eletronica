using FacturacionElectronica.Domain.Enums;

namespace FacturacionElectronica.Domain.Entities;

public sealed class UsuarioEmpresa
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmpresaId { get; set; }
    public Guid UsuarioId { get; set; }
    public RolEmpresa Rol { get; set; } = RolEmpresa.Consulta;
    public bool Activo { get; set; } = true;
    public DateTimeOffset AsignadoUtc { get; set; } = DateTimeOffset.UtcNow;
    public Empresa? Empresa { get; set; }
}
