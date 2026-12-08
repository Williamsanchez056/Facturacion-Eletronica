namespace FacturacionElectronica.Domain.Entities;

public sealed class Sucursal
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EmpresaId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public bool EsPrincipal { get; set; }
    public bool Activa { get; set; } = true;
    public DateTimeOffset CreadaUtc { get; set; } = DateTimeOffset.UtcNow;
}
