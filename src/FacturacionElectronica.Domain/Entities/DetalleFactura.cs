namespace FacturacionElectronica.Domain.Entities;

public sealed class DetalleFactura
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmpresaId { get; set; }
    public Guid FacturaId { get; set; }
    public Guid? ProductoId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Descuento { get; set; }
    public decimal TasaItbis { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Itbis { get; set; }
    public decimal TotalLinea { get; set; }
    public Factura? Factura { get; set; }
}
