# Modelo SQL Server multiempresa

## Entidades base
| Tabla | Uso |
| --- | --- |
| Empresas | Razon social, RNC, plan y estado del tenant. |
| AspNetUsers / AspNetRoles | Cuentas y roles globales de plataforma. |
| UsuariosEmpresas | Membresia, rol y estado de cada usuario en cada tenant. |
| Sucursales | Sucursales propias de una empresa. |
| SuscripcionesEmpresas | Historial de plan y limites SaaS. |
| Clientes | Clientes propios de una empresa. |
| Productos | Catalogo de bienes y servicios por empresa. |
| Facturas | Cabecera y totales. |
| DetallesFactura | Lineas con empresa, cantidad, importes e impuestos. |
| ComprobantesElectronicos | Numero e-CF, estado, seguimiento y hash. |

## Indices y restricciones
- `Empresas.Rnc` es unico.
- `Clientes(EmpresaId, Identificacion)` es unico.
- `Productos(EmpresaId, Codigo)` es unico.
- `Facturas(EmpresaId, NumeroInterno)` es unico.
- `ComprobantesElectronicos(EmpresaId, NumeroEcf)` es unico.
- `UsuariosEmpresas(EmpresaId, UsuarioId)` es unico.
- `Sucursales(EmpresaId, Codigo)` es unico.
- Un indice filtrado permite una sola sucursal principal por empresa.
- Restricciones CHECK limitan cantidades y valores no negativos.

## Claves compuestas multi-tenant
Clientes, Productos y Facturas exponen claves alternativas `(EmpresaId, Id)`. Las facturas referencian clientes con `(EmpresaId, ClienteId)`; los detalles referencian factura y producto incluyendo EmpresaId; los comprobantes referencian la factura tambien con EmpresaId. La base de datos rechaza referencias cruzadas entre tenants aun si un error de servicio intentara construirlas.

## Precisions
- Precio unitario y cantidad: DECIMAL(18,4).
- Tasas: DECIMAL(9,4).
- Importes monetarios: DECIMAL(18,2).
- RowVersion en Facturas para concurrencia optimista.

## Seguridad
Los filtros EF Core evitan lecturas accidentales entre empresas y el contexto valida escrituras. Los administradores de plataforma solo acceden a datos globales mediante servicios dedicados. Evaluar RLS de SQL Server para una barrera adicional en la base de datos.

## Pendiente
Migracion EF versionada, secuencias fiscales con bloqueo transaccional, auditoria de cambios, politicas de retencion, backup cifrado y pruebas de restauracion.
