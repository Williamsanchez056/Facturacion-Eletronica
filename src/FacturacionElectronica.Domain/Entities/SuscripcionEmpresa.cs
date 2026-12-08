using FacturacionElectronica.Domain.Enums;

namespace FacturacionElectronica.Domain.Entities;

public sealed class SuscripcionEmpresa
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmpresaId { get; set; }
    public PlanEmpresa Plan { get; set; } = PlanEmpresa.Prueba;
    public DateTimeOffset InicioUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? FinUtc { get; set; }
    public int MaximoUsuarios { get; set; } = 2;
    public bool Activa { get; set; } = true;
}
