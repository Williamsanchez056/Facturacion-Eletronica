# Arquitectura SaaS

## Proyectos
| Proyecto | Responsabilidad |
| --- | --- |
| Domain | Entidades, enumeraciones y reglas invariantes. |
| Application | Contratos, abstracciones y casos de uso. |
| Infrastructure | EF Core, SQL Server, Identity, persistencia e integraciones. |
| Web | Blazor, componentes y composicion de dependencias. |
| Domain.Tests | Pruebas automatizadas de reglas del dominio. |

## Reglas de calculo de facturas
- La calculadora trabaja con facturas en borrador.
- El subtotal de cada linea se calcula con cantidad por precio unitario.
- El descuento se expresa como importe monetario por linea, no como porcentaje.
- La base imponible es el subtotal menos el descuento.
- La tasa de ITBIS se recibe como dato de entrada; no se inventa ni se fija globalmente.
- ITBIS y totales se redondean por linea a dos decimales con redondeo alejandose de cero en los empates.
- Los totales de factura se suman a partir de los importes ya redondeados de sus lineas.
- Una factura emitida no puede recalcularse con esta operacion.

Esta calculadora cubre aritmetica de borradores, no la clasificacion fiscal de productos ni todas las reglas DGII. Las exenciones, retenciones, notas fiscales y validaciones XML requieren reglas adicionales y pruebas propias.

## Modelo multiempresa
- Una cuenta Identity puede pertenecer a varias empresas.
- `UsuariosEmpresas` asigna un rol y estado a cada membresia.
- `UsuarioSistema.EmpresaActivaId` recuerda el tenant preferido.
- La fabrica de claims verifica membresias activas y agrega `empresa_id` y `empresa_rol`.
- La empresa activa se resuelve desde el principal autenticado, nunca desde un identificador elegido libremente en el navegador.

## Acceso a datos
- `ICurrentTenant` expone el tenant resuelto en el circuito de Blazor.
- El servicio de tenant escucha los cambios de estado de autenticacion para refrescar el contexto cuando cambia la sesion.
- `ApplicationDbContext` aplica filtros globales parametrizados por tenant.
- El contexto valida escrituras a entidades con `EmpresaId`.
- Claves alternativas compuestas permiten crear FK que incluyen el tenant y bloquean relaciones cruzadas.
- El acceso a datos de plataforma usa servicios especificos con autorizacion elevada y auditoria.

## Flujo recomendado de peticiones
1. Identity autentica la cuenta.
2. La fabrica de principal verifica membresias y selecciona una empresa activa.
3. El contexto Blazor resuelve el claim firmado de empresa.
4. La capa Application valida la politica y el tenant.
5. EF Core filtra consultas automaticamente.
6. SQL Server valida las claves y restricciones.
7. Los cambios fiscales se guardan en transacciones y con trazabilidad.

## Limites actuales
Esta rama implementa el modelo de membresias, el contexto de tenant, los filtros, los guardas de escritura, la actualizacion del contexto al cambiar la autenticacion y la calculadora aritmetica de facturas en borrador. Todavia faltan selector de empresa, altas/invitaciones, MFA, migracion inicial, servicios CRUD, secuencias fiscales transaccionales, auditoria funcional, pruebas automatizadas de aislamiento e integracion DGII.
