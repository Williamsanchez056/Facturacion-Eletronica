namespace FacturacionElectronica.Application.Security;

public static class RolesSistema
{
    public const string SuperAdministrador = "SuperAdministrador";
    public const string AdministradorEmpresa = "AdministradorEmpresa";
    public const string Contador = "Contador";
    public const string Facturador = "Facturador";
    public const string Consulta = "Consulta";
    public const string Auditor = "Auditor";
}

public static class PoliticasSistema
{
    public const string AdministracionSistema = "AdministracionSistema";
    public const string AdministracionEmpresa = "AdministracionEmpresa";
    public const string EmitirFacturas = "EmitirFacturas";
    public const string ConsultarReportes = "ConsultarReportes";
}
