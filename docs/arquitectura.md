# Arquitectura

## Estilo
La solucion utiliza separacion por capas y dependencias dirigidas hacia el dominio. La interfaz no contiene reglas fiscales ni consultas SQL directas.

## Proyectos
| Proyecto | Responsabilidad |
| --- | --- |
| Domain | Entidades, enumeraciones y reglas invariantes. |
| Application | Casos de uso, DTOs, autorizacion de operaciones y contratos. |
| Infrastructure | EF Core, SQL Server, Identity, firma/almacenamiento e integraciones externas. |
| Web | Blazor, endpoints HTTP, autenticacion y composicion de dependencias. |

## Reglas
- Domain no referencia los demas proyectos.
- Application referencia Domain.
- Infrastructure implementa las abstracciones y persiste Domain.
- Web referencia Application e Infrastructure.
- Ningun componente Razor accede directamente a DbContext.

## Flujo de facturacion previsto
1. El usuario autenticado selecciona una empresa para la cual tiene permisos.
2. La aplicacion valida cliente, productos, impuestos y datos fiscales.
3. El servidor recalcula los importes; el navegador nunca determina el total definitivo.
4. Una transaccion reserva el identificador interno y la secuencia fiscal cuando corresponda.
5. El documento se congela al emitirlo.
6. El adaptador fiscal genera, valida, firma y transmite el XML.
7. Las respuestas DGII y los cambios de estado se registran de forma idempotente.
8. La representacion impresa se genera desde el documento fiscal persistido.

## Limites
Este es un esqueleto inicial. Aun faltan casos de uso, contexto de empresa, servicio de secuencias, generador/firma XML, integracion DGII, migraciones, interfaz de acceso y pruebas automatizadas.
