using FacturacionElectronica.Domain.Enums;

namespace FacturacionElectronica.Domain.Entities;

public sealed class ComprobanteElectronico
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmpresaId { get; set; }
    public Guid FacturaId { get; set; }
    public string NumeroEcf { get; set; } = string.Empty;
    public TipoComprobanteElectronico Tipo { get; set; }
    public EstadoComprobanteElectronico Estado { get; set; } = EstadoComprobanteElectronico.Pendiente;
    public string? CodigoSeguimiento { get; set; }
    public string? HashDocumento { get; set; }
    public DateTimeOffset? EnviadoUtc { get; set; }
    public DateTimeOffset? RespuestaUtc { get; set; }
    public Factura? Factura { get; set; }
}
