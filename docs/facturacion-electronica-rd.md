# Facturacion electronica en Republica Dominicana

## Fuente tecnica
La implementacion debe seguir la documentacion vigente de la DGII:
https://dgii.gov.do/cicloContribuyente/facturacion/comprobantesFiscalesElectronicosE-CF/Paginas/documentacionSobreE-CF.aspx

El portal incluye descripciones tecnicas de servicios emisores y servicios DGII, formatos XML, XSD por tipo de e-CF, acuse de recibo, aprobacion comercial, anulacion y resumen de factura de consumo. Se debe revisar la version publicada antes de cada cambio de integracion.

## Tipos de e-CF
| Codigo | Tipo |
| --- | --- |
| 31 | Factura de Credito Fiscal Electronica |
| 32 | Factura de Consumo Electronica |
| 33 | Nota de Debito Electronica |
| 34 | Nota de Credito Electronica |
| 41 | Compras Electronico |
| 43 | Gastos Menores Electronico |
| 44 | Regimenes Especiales Electronico |
| 45 | Gubernamental Electronico |
| 46 | Exportaciones Electronico |
| 47 | Pagos al Exterior Electronico |

El numero e-CF usa la serie E, dos digitos para el tipo y diez digitos secuenciales: trece caracteres en total. Solo debe utilizarse bajo las autorizaciones y condiciones de la DGII.

## Flujo tecnico previsto
1. Validar emisor, adquiriente, detalle, impuestos y referencias.
2. Reservar el numero e-CF de forma atomica.
3. Generar XML con la estructura y namespace exactos del XSD aplicable.
4. Validar XML con el XSD oficial correspondiente.
5. Firmar XML con el certificado digital autorizado para procedimientos tributarios.
6. Transmitir al ambiente DGII configurado y guardar el identificador de seguimiento.
7. Procesar respuesta y guardar XML de respuesta y su hash.
8. Atender acuses, aprobacion comercial, anulaciones y resumen de consumo segun las reglas vigentes.
9. Generar representacion impresa conforme al modelo DGII.

## Seguridad del certificado
El certificado y su clave privada se administran fuera del repositorio. No almacenar contrasenas del certificado en texto plano ni registrar claves, tokens o contenido fiscal sensible en logs. Controlar acceso, vigencia, renovacion y revocacion.

## Condicion de produccion
La DGII indica que solo contribuyentes previamente autorizados pueden emitir e-CF. El desarrollo de software no concede esa autorizacion. Antes de produccion se deben completar pruebas de integracion y el proceso de certificacion/autorizacion aplicable.

## Referencias oficiales
- [Documentacion sobre e-CF - DGII](https://dgii.gov.do/cicloContribuyente/facturacion/comprobantesFiscalesElectronicosE-CF/Paginas/documentacionSobreE-CF.aspx)
- [Tipos y estructura e-CF - DGII](https://dgii.gov.do/cicloContribuyente/facturacion/comprobantesFiscalesElectronicosE-CF/Paginas/TipoyEstructurae-CF.aspx)
