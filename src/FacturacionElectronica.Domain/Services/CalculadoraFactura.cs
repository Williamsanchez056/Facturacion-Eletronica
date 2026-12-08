using FacturacionElectronica.Domain.Entities;
using FacturacionElectronica.Domain.Enums;

namespace FacturacionElectronica.Domain.Services;

/// <summary>
/// Calcula importes aritmeticos de una factura en borrador.
/// No determina tasas fiscales ni sustituye las validaciones especificas de cada e-CF.
/// </summary>
public static class CalculadoraFactura
{
    private const int DecimalesMonetarios = 2;

    /// <summary>
    /// Calcula cada linea y obtiene los totales a partir de los importes ya redondeados.
    /// El descuento recibido es un importe monetario por linea, no un porcentaje.
    /// </summary>
    public static ResultadoCalculoFactura Calcular(IEnumerable<LineaFacturaEntrada> lineas)
    {
        ArgumentNullException.ThrowIfNull(lineas);

        var entradas = lineas.ToArray();

        if (entradas.Length == 0)
        {
            throw new ArgumentException(
                "La factura debe contener al menos una linea.",
                nameof(lineas));
        }

        var lineasCalculadas = entradas
            .Select(CalcularLinea)
            .ToArray();

        return new ResultadoCalculoFactura(
            Array.AsReadOnly(lineasCalculadas),
            lineasCalculadas.Sum(linea => linea.Subtotal),
            lineasCalculadas.Sum(linea => linea.Descuento),
            lineasCalculadas.Sum(linea => linea.Itbis),
            lineasCalculadas.Sum(linea => linea.TotalLinea));
    }

    /// <summary>
    /// Aplica el resultado a una factura que aun esta en borrador.
    /// Las facturas emitidas no se modifican: deben corregirse mediante el documento fiscal que corresponda.
    /// </summary>
    public static ResultadoCalculoFactura Aplicar(
        Factura factura,
        IEnumerable<LineaFacturaEntrada> lineas)
    {
        ArgumentNullException.ThrowIfNull(factura);

        if (factura.Estado != EstadoFactura.Borrador)
        {
            throw new InvalidOperationException(
                "Solo se pueden recalcular facturas que se encuentren en borrador.");
        }

        var resultado = Calcular(lineas);

        factura.Detalles.Clear();

        foreach (var linea in resultado.Lineas)
        {
            factura.Detalles.Add(new DetalleFactura
            {
                EmpresaId = factura.EmpresaId,
                FacturaId = factura.Id,
                ProductoId = linea.ProductoId,
                Descripcion = linea.Descripcion,
                Cantidad = linea.Cantidad,
                PrecioUnitario = linea.PrecioUnitario,
                Descuento = linea.Descuento,
                TasaItbis = linea.TasaItbis,
                Subtotal = linea.Subtotal,
                Itbis = linea.Itbis,
                TotalLinea = linea.TotalLinea,
                Factura = factura
            });
        }

        factura.Subtotal = resultado.Subtotal;
        factura.DescuentoTotal = resultado.DescuentoTotal;
        factura.ItbisTotal = resultado.ItbisTotal;
        factura.Total = resultado.Total;

        return resultado;
    }

    private static LineaFacturaCalculada CalcularLinea(LineaFacturaEntrada entrada)
    {
        if (string.IsNullOrWhiteSpace(entrada.Descripcion))
        {
            throw new ArgumentException(
                "La descripcion de la linea es obligatoria.",
                nameof(entrada.Descripcion));
        }

        if (entrada.Descripcion.Length > 250)
        {
            throw new ArgumentException(
                "La descripcion no puede superar los 250 caracteres.",
                nameof(entrada.Descripcion));
        }

        if (entrada.Cantidad <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(entrada.Cantidad),
                "La cantidad debe ser mayor que cero.");
        }

        if (entrada.PrecioUnitario < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(entrada.PrecioUnitario),
                "El precio unitario no puede ser negativo.");
        }

        if (entrada.Descuento < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(entrada.Descuento),
                "El descuento no puede ser negativo.");
        }

        if (entrada.TasaItbis is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(entrada.TasaItbis),
                "La tasa de ITBIS debe estar entre 0 y 100.");
        }

        var subtotal = Redondear(entrada.Cantidad * entrada.PrecioUnitario);
        var descuento = Redondear(entrada.Descuento);

        if (descuento > subtotal)
        {
            throw new ArgumentException(
                "El descuento de una linea no puede superar su subtotal.",
                nameof(entrada.Descuento));
        }

        var baseImponible = Redondear(subtotal - descuento);
        var itbis = Redondear(baseImponible * entrada.TasaItbis / 100m);
        var totalLinea = Redondear(baseImponible + itbis);

        return new LineaFacturaCalculada(
            entrada.ProductoId,
            entrada.Descripcion.Trim(),
            entrada.Cantidad,
            entrada.PrecioUnitario,
            descuento,
            entrada.TasaItbis,
            subtotal,
            baseImponible,
            itbis,
            totalLinea);
    }

    private static decimal Redondear(decimal importe)
    {
        return decimal.Round(
            importe,
            DecimalesMonetarios,
            MidpointRounding.AwayFromZero);
    }
}

/// <summary>
/// Datos necesarios para calcular una linea. Descuento es un importe monetario.
/// La tasa de ITBIS debe ser proporcionada por la regla fiscal o el producto correspondiente.
/// </summary>
public sealed record LineaFacturaEntrada(
    Guid? ProductoId,
    string Descripcion,
    decimal Cantidad,
    decimal PrecioUnitario,
    decimal Descuento,
    decimal TasaItbis);

public sealed record LineaFacturaCalculada(
    Guid? ProductoId,
    string Descripcion,
    decimal Cantidad,
    decimal PrecioUnitario,
    decimal Descuento,
    decimal TasaItbis,
    decimal Subtotal,
    decimal BaseImponible,
    decimal Itbis,
    decimal TotalLinea);

public sealed record ResultadoCalculoFactura(
    IReadOnlyList<LineaFacturaCalculada> Lineas,
    decimal Subtotal,
    decimal DescuentoTotal,
    decimal ItbisTotal,
    decimal Total);
