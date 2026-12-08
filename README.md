# Facturacion Electronica

Sistema de facturacion electronica para Republica Dominicana, construido con .NET 11, Blazor Web App, BlazorBootstrap y SQL Server.

> **Estado:** estructura inicial en construccion. Esta version aun no emite e-CF ni esta certificada/autorizada por la DGII.

## Tecnologia
- .NET 11 y ASP.NET Core.
- Blazor Web App con Interactive Server.
- BlazorBootstrap 4.1.0.
- Entity Framework Core 11 y Microsoft SQL Server.
- ASP.NET Core Identity con roles y cookies protegidas.
- XML validado contra los XSD vigentes de la DGII.

.NET 11 fue publicado el 10 de noviembre de 2026 y es STS con soporte hasta el 14 de noviembre de 2028. Se utiliza EF Core 11.0.0 y el proveedor oficial de SQL Server.

## Estructura
- `src/FacturacionElectronica.Domain`: entidades y reglas del dominio.
- `src/FacturacionElectronica.Application`: contratos y politicas.
- `src/FacturacionElectronica.Infrastructure`: Identity, EF Core y persistencia SQL Server.
- `src/FacturacionElectronica.Web`: interfaz Blazor y configuracion ASP.NET Core.
- `docs/`: arquitectura, seguridad, base de datos e integracion DGII.

## Requisitos
1. .NET 11 SDK (11.0.100 o posterior compatible).
2. SQL Server.
3. Visual Studio 2026 o Visual Studio Code con soporte C#.

## Configuracion local
Desde la raiz del repositorio:

```powershell
dotnet tool install --global dotnet-ef --version 11.0.0
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=FacturacionElectronica;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=False;" --project src/FacturacionElectronica.Web/FacturacionElectronica.Web.csproj
dotnet restore FacturacionElectronica.sln
dotnet build FacturacionElectronica.sln --configuration Release
```

Ajusta el servidor a tu instalacion. No agregues contrasenas, certificados ni cadenas de conexion reales al repositorio.

Cuando se agregue la primera migracion:

```powershell
dotnet ef database update --project src/FacturacionElectronica.Infrastructure/FacturacionElectronica.Infrastructure.csproj --startup-project src/FacturacionElectronica.Web/FacturacionElectronica.Web.csproj
dotnet run --project src/FacturacionElectronica.Web/FacturacionElectronica.Web.csproj
```

La aplicacion requiere `ConnectionStrings:DefaultConnection`; si falta, se detendra con un error explicito.

## Seguridad
Identity se configura con contrasenas de 14 caracteres, bloqueo temporal, email confirmado y cookies seguras. Los roles iniciales son SuperAdministrador, AdministradorEmpresa, Contador, Facturador, Consulta y Auditor.

Cada operacion de negocio debera validar en servidor los permisos del usuario y la empresa propietaria del recurso. Los certificados fiscales y secretos se guardaran fuera del repositorio. Las facturas emitidas seran inmutables; las correcciones se realizaran mediante los documentos fiscales permitidos.

Consulta [docs/arquitectura.md](docs/arquitectura.md), [docs/seguridad.md](docs/seguridad.md), [docs/base-de-datos.md](docs/base-de-datos.md) y [docs/facturacion-electronica-rd.md](docs/facturacion-electronica-rd.md).

## Documentacion oficial
La DGII publica descripciones tecnicas, formatos XML, XSD por tipo de e-CF, acuses, aprobaciones comerciales y anulaciones en su [portal oficial de documentacion e-CF](https://dgii.gov.do/cicloContribuyente/facturacion/comprobantesFiscalesElectronicosE-CF/Paginas/documentacionSobreE-CF.aspx).

**No utilizar en produccion** hasta completar pruebas, integracion con servicios oficiales y el proceso de autorizacion/certificacion aplicable.
