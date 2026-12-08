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
    public bool Activa { get; set; } = true;
    public DateTimeOffset CreadaUtc { get; set; } = DateTimeOffset.UtcNow;
}
