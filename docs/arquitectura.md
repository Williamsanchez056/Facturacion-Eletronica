# Arquitectura SaaS

## Proyectos
| Proyecto | Responsabilidad |
| --- | --- |
| Domain | Entidades, enumeraciones y reglas invariantes. |
| Application | Contratos, abstracciones y casos de uso. |
| Infrastructure | EF Core, SQL Server, Identity, persistencia e integraciones. |
| Web | Blazor, componentes y composicion de dependencias. |

## Modelo multiempresa
- Una cuenta Identity puede pertenecer a varias empresas.
- `UsuariosEmpresas` asigna un rol y estado a cada membresia.
- `UsuarioSistema.EmpresaActivaId` recuerda el tenant preferido.
- La fabrica de claims verifica membresias activas y agrega `empresa_id` y `empresa_rol`.
- La empresa activa se resuelve desde el principal autenticado, nunca desde un identificador elegido libremente en el navegador.

## Acceso a datos
- `ICurrentTenant` expone el tenant resuelto en el circuito de Blazor.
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
Esta rama implementa el modelo de membresias, el contexto de tenant, los filtros y los guardas de escritura. Todavia faltan selector de empresa, altas/invitaciones, MFA, migracion inicial, servicios CRUD, secuencias fiscales transaccionales, auditoria funcional, pruebas automatizadas de aislamiento e integracion DGII.
