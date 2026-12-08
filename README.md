# Facturacion Electronica

Plataforma SaaS de facturacion electronica para Republica Dominicana, construida con .NET 11, Blazor Web App, BlazorBootstrap y SQL Server.

> **Estado:** base tecnica multiempresa en desarrollo. No emite e-CF en produccion ni sustituye el proceso de autorizacion de la DGII.

## Stack
- .NET 11 / ASP.NET Core.
- Blazor Web App con Interactive Server.
- BlazorBootstrap 4.1.0.
- Entity Framework Core 11 y SQL Server.
- ASP.NET Core Identity con membresias por empresa.
- Filtros globales multi-tenant, validacion de escritura y claves foraneas compuestas.

## Arquitectura
- `src/FacturacionElectronica.Domain`: entidades, estados y reglas.
- `src/FacturacionElectronica.Application`: contratos y abstracciones.
- `src/FacturacionElectronica.Infrastructure`: Identity, EF Core y SQL Server.
- `src/FacturacionElectronica.Web`: interfaz Blazor y composicion de dependencias.
- `docs/`: decisiones tecnicas, seguridad, datos y DGII.

## Multiempresa SaaS
Una misma cuenta puede tener membresias en empresas distintas. El rol se asigna por membresia, no como permiso global. Al autenticarse, la aplicacion incorpora al principal un identificador de empresa seleccionado desde la tabla de membresias activas.

Las tablas de negocio aplican filtros globales de EF Core. Las escrituras tambien comprueban que el EmpresaId coincida con el contexto autenticado. Las relaciones entre facturas, clientes, productos, detalles y comprobantes utilizan claves compuestas que incluyen EmpresaId para impedir referencias cruzadas aun cuando exista un error de aplicacion.

Los administradores de plataforma deben usar operaciones administrativas explicitas y auditadas; no se desactivan los filtros globales para las pantallas normales.

## Seguridad
- Identity, contrasenas robustas, bloqueo temporal y confirmacion de correo.
- Roles globales reservados para administracion de plataforma.
- Roles de empresa separados: Administrador, Contador, Facturador, Consulta y Auditor.
- Cookies HttpOnly/Secure/SameSite, HTTPS, HSTS y cabeceras defensivas.
- Las cadenas de conexion y certificados se configuran fuera del repositorio.
- Los documentos fiscales emitidos deben conservar su integridad e historial.

La aplicacion todavia requiere MFA, flujos de inicio y recuperacion de sesion, selector de empresa, aprovisionamiento seguro, auditoria funcional y pruebas de aislamiento antes de produccion.

## Base de datos
SQL Server es la fuente transaccional. El modelo usa DECIMAL para dinero, indices unicos compuestos, restricciones CHECK, claves foraneas restrictivas y RowVersion en facturas. La numeracion fiscal concurrente y las migraciones versionadas siguen pendientes.

## Configuracion local
Requisitos: .NET 11 SDK y SQL Server.

```powershell
dotnet tool install --global dotnet-ef --version 11.0.0
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=FacturacionElectronica;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=False;" --project src/FacturacionElectronica.Web/FacturacionElectronica.Web.csproj
dotnet restore FacturacionElectronica.sln
dotnet build FacturacionElectronica.sln --configuration Release
dotnet run --project src/FacturacionElectronica.Web/FacturacionElectronica.Web.csproj
```

Cambia el servidor segun tu instalacion. Nunca subas cadenas de conexion, contrasenas o certificados a Git.

## Documentacion DGII
La implementacion fiscal debe utilizar las especificaciones, XML, XSD y servicios publicados por la [DGII](https://dgii.gov.do/cicloContribuyente/facturacion/comprobantesFiscalesElectronicosE-CF/Paginas/documentacionSobreE-CF.aspx). El software no concede por si mismo autorizacion para emitir e-CF.
