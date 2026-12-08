# Modelo de datos SQL Server

## Criterios
- SQL Server es la fuente transaccional principal.
- EF Core 11 gestiona el modelo y las migraciones.
- Las claves primarias usan Guid; identificadores fiscales se guardan como texto para preservar ceros iniciales.
- Los importes usan DECIMAL, nunca FLOAT/REAL.
- RowVersion detecta actualizaciones concurrentes de facturas.
- Las relaciones fiscales usan restricciones y no se borran en cascada.
- Toda consulta de negocio se limita a la empresa autorizada.

## Entidades iniciales
| Tabla | Uso |
| --- | --- |
| Empresas | Razon social, RNC, moneda y estado. |
| AspNetUsers / AspNetRoles | Identidad y roles de usuarios. |
| Clientes | Compradores asociados a una empresa. |
| Productos | Catalogo de bienes/servicios y tasa ITBIS configurada. |
| Facturas | Cabecera, cliente, fechas, estado y totales. |
| DetallesFactura | Descripcion historica, cantidad, precio e impuestos por linea. |
| ComprobantesElectronicos | Numero e-CF, tipo, estado, seguimiento y hash del documento. |

## Indices y restricciones previstos
- Empresas.Rnc: UNIQUE.
- Clientes(EmpresaId, Identificacion): UNIQUE.
- Productos(EmpresaId, Codigo): UNIQUE.
- Facturas(EmpresaId, NumeroInterno): UNIQUE.
- ComprobantesElectronicos(EmpresaId, NumeroEcf): UNIQUE.
- FK hacia Empresa, Cliente y Factura con DELETE RESTRICT.
- Validar cantidades mayores que cero, tasas dentro del catalogo fiscal y totales recalculados en servidor.

## Tipos numericos
- Precio de catalogo y precio unitario: DECIMAL(18,4).
- Cantidad: DECIMAL(18,4).
- Tasas: DECIMAL(9,4).
- Totales monetarios: DECIMAL(18,2), aplicando reglas de redondeo DGII.

La precision definitiva y el redondeo por linea/documento deben ajustarse al formato e-CF y a las reglas fiscales vigentes.

## Secuencias y concurrencia
La numeracion e-CF no se calcula con MAX()+1. Se implementara una tabla de secuencias con clave por empresa/tipo, bloqueo transaccional y restriccion UNIQUE. El envio a DGII usara clave de idempotencia y persistira la respuesta antes de permitir reintentos.

## Inmutabilidad fiscal
Los documentos emitidos no se editan ni eliminan. Se conservan datos originales, XML firmado, hash, respuestas y marcas de tiempo. La correccion se realiza con el documento fiscal permitido, por ejemplo nota de credito/debito.
