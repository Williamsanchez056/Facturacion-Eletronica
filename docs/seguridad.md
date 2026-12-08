# Seguridad

## Identidad
La aplicacion usa ASP.NET Core Identity con claves Guid, roles y proveedores de token. La configuracion inicial exige contrasenas de 14 caracteres, cinco caracteres unicos, mayuscula, minuscula, digito y caracter no alfanumerico. Las cuentas se bloquean temporalmente despues de cinco intentos fallidos y requieren email confirmado.

Antes de produccion se debe implementar y probar confirmacion de email, restablecimiento de contrasena, autenticacion multifactor, recuperacion MFA y revocacion de sesiones. Los roles no deben asignarse desde el navegador.

## Autorizacion
Roles iniciales: SuperAdministrador, AdministradorEmpresa, Contador, Facturador, Consulta y Auditor. Las politicas se evalúan en servidor. Cada caso de uso debe comprobar el permiso y la empresa propietaria del recurso. Conocer un GUID o una URL no concede acceso.

## Aislamiento de empresas
Los datos comerciales incluyen EmpresaId. Antes de habilitar CRUD se debe implementar un contexto de empresa confiable derivado de la identidad autenticada, aplicar filtros obligatorios en repositorios/consultas y comprobar la empresa en cada comando. No se debe aceptar EmpresaId como autoridad si viene directamente de un formulario o query string.

## Proteccion HTTP
- Cookies HttpOnly, Secure y SameSite=Lax, con prefijo __Host- y ruta raiz.
- HTTPS y HSTS fuera de desarrollo.
- Antiforgery de ASP.NET Core.
- Cabeceras X-Content-Type-Options, X-Frame-Options, Referrer-Policy y Permissions-Policy.
- Limites de peticiones en login, recuperacion y envio a DGII.
- Validacion de entradas, salida codificada y consultas parametrizadas.
- Mensajes de error sin trazas, secretos o datos fiscales en produccion.

## Secretos y certificados
Cadenas de conexion, contrasenas, tokens y certificados no se almacenan en Git. En desarrollo se usan User Secrets; en produccion, un gestor de secretos y almacenamiento cifrado con permisos minimos. La clave privada del certificado fiscal no se exporta ni registra en logs. Se controla acceso, vigencia, rotacion y revocacion.

## Auditoria
Registrar usuario, empresa, fecha UTC, accion, recurso, resultado y correlacion. No incluir contrasenas, tokens, claves privadas ni XML con datos personales en logs ordinarios. Los eventos fiscales deben ser append-only.

## Operacion segura
- SQL Server con usuario de aplicacion de privilegios minimos.
- Cifrado de conexiones y respaldos.
- Backups y pruebas de restauracion.
- Migraciones revisadas y aplicadas de forma controlada.
- Escaneo de dependencias y pruebas de autorizacion/aislamiento.
- Alertas por intentos de acceso, fallos de integracion y operaciones fiscales anormales.

La configuracion inicial no equivale a una auditoria de seguridad. No declarar el sistema listo para produccion sin completar estas tareas.
