using FacturacionElectronica.Domain.Enums;

namespace FacturacionElectronica.Domain.Entities;

public sealed class Factura
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmpresaId { get; set; }
    public Guid ClienteId { get; set; }
    public string NumeroInterno { get; set; } = string.Empty;
    public DateTimeOffset FechaEmisionUtc { get; set; } = DateTimeOffset.UtcNow;
    public TipoComprobanteElectronico TipoComprobante { get; set; } = TipoComprobanteElectronico.FacturaCreditoFiscal;
    public EstadoFactura Estado { get; set; } = EstadoFactura.Borrador;
    public string CodigoMoneda { get; set; } = "DOP";
    public decimal Subtotal { get; set; }
    public decimal DescuentoTotal { get; set; }
    public decimal ItbisTotal { get; set; }
    public decimal Total { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public Cliente? Cliente { get; set; }
    public ICollection<DetalleFactura> Detalles { get; set; } = new List<DetalleFactura>();
    public ICollection<ComprobanteElectronico> ComprobantesElectronicos { get; set; } = new List<ComprobanteElectronico>();
}
