using FacturacionElectronica.Domain.Enums;

namespace FacturacionElectronica.Domain.Entities;

public sealed class Empresa
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string RazonSocial { get; set; } = string.Empty;
    public string? NombreComercial { get; set; }
    public string Rnc { get; set; } = string.Empty;
    public string CodigoMoneda { get; set; } = "DOP";
    public string? Correo { get; set; }
    public string? Telefono { get; set; }
    public EstadoEmpresa Estado { get; set; } = EstadoEmpresa.Provisionando;
    public PlanEmpresa Plan { get; set; } = PlanEmpresa.Prueba;
    public DateTimeOffset CreadaUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? FinPruebaUtc { get; set; }
}
