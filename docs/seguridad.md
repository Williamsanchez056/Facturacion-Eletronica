# Seguridad y aislamiento multiempresa

## Identidad y membresias
ASP.NET Core Identity autentica usuarios. La tabla `UsuariosEmpresas` asocia una cuenta con una o varias empresas y asigna un rol independiente en cada membresia. Los roles globales se reservan para operaciones de plataforma; los permisos empresariales no se comparten entre companias.

El claim `empresa_id` se genera en el servidor leyendo una membresia activa del usuario y verificando el estado de la empresa mediante una consulta explicita entre membresias y empresas. Ambos conjuntos ignoran sus filtros globales solo en esta consulta de autenticacion, porque todavia no existe un tenant seleccionado durante el inicio de sesion. No se debe aceptar el identificador del tenant desde formularios, query strings, cabeceras personalizadas del cliente ni parametros de ruta como autoridad.

## Defensa en profundidad
1. **Identidad autenticada:** el principal debe provenir del mecanismo de autenticacion del servidor.
2. **Tenant actual:** `ICurrentTenant` extrae el claim firmado `empresa_id` del estado de autenticacion de Blazor.
3. **Filtros globales:** Empresas, Sucursales, UsuariosEmpresas, Suscripciones, Clientes, Productos, Facturas, DetallesFactura y ComprobantesElectronicos devuelven solo registros del tenant actual. Cuando no hay empresa seleccionada, el filtro no devuelve filas.
4. **Validacion de escritura:** `ApplicationDbContext` rechaza altas, cambios o eliminaciones cuyo EmpresaId no coincide con el tenant autenticado.
5. **Integridad relacional:** factura/cliente, detalle/factura, detalle/producto y comprobante/factura usan claves compuestas que incorporan EmpresaId.
6. **No hay bypass en pantallas:** `IgnoreQueryFilters` se limita a servicios de plataforma/membresias especialmente autorizados, no a consultas ordinarias.

## Roles por empresa
- Administrador: administra la configuracion y los miembros de su empresa.
- Contador: consulta documentacion fiscal, pagos y reportes.
- Facturador: prepara y emite documentos dentro de las autorizaciones concedidas.
- Consulta: lectura limitada.
- Auditor: lectura de trazabilidad y reportes permitidos.

Las autorizaciones en pagina no sustituyen las comprobaciones del servicio/caso de uso. Cada operacion debe validar permiso, tenant y propiedad de cada recurso relacionado.

## Proteccion de cuenta y transporte
Identity exige contrasenas robustas, confirma correo y aplica bloqueo tras intentos fallidos. Las cookies son HttpOnly, Secure, SameSite=Lax y tienen nombre con prefijo __Host-. Se habilitan HTTPS, HSTS fuera de desarrollo y cabeceras defensivas. MFA y los flujos de recuperacion segura se deben completar antes de produccion.

## Riesgos pendientes
- El selector de empresa debe comprobar membresia activa antes de cambiar el claim.
- El aprovisionamiento de una empresa y del primer administrador debe ser un flujo transaccional restringido.
- Debe existir auditoria append-only para cambios de miembros, roles y documentos fiscales.
- Se necesitan pruebas automatizadas negativas: usuario de A no lee, modifica, elimina ni relaciona filas de B.
- Para despliegues regulados/alta criticidad se debe evaluar SQL Server Row-Level Security como segunda barrera en la base de datos.

No afirmar que el sistema es invulnerable ni desplegarlo a produccion sin pruebas de seguridad, revisiones de configuracion y restauracion de respaldos.
