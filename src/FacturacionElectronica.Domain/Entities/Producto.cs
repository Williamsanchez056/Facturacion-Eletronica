namespace FacturacionElectronica.Domain.Entities;

public sealed class Producto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmpresaId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = "UND";
    public decimal PrecioUnitario { get; set; }
    public decimal TasaItbis { get; set; }
    public bool Activo { get; set; } = true;
}
