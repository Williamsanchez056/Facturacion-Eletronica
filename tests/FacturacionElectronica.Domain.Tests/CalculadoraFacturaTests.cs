using FacturacionElectronica.Domain.Entities;
using FacturacionElectronica.Domain.Enums;
using FacturacionElectronica.Domain.Services;
using Xunit;

namespace FacturacionElectronica.Domain.Tests;

public sealed class CalculadoraFacturaTests
{
    [Fact]
    public void Calcular_DescuentaAntesDeCalcularItbis()
    {
        var resultado = CalculadoraFactura.Calcular(
        [
            new LineaFacturaEntrada(
                null,
                "Servicio de soporte",
                2m,
                100m,
                10m,
                18m)
        ]);

        var linea = Assert.Single(resultado.Lineas);

        Assert.Equal(200m, resultado.Subtotal);
        Assert.Equal(10m, resultado.DescuentoTotal);
        Assert.Equal(34.20m, resultado.ItbisTotal);
        Assert.Equal(224.20m, resultado.Total);
        Assert.Equal(190m, linea.BaseImponible);
        Assert.Equal(34.20m, linea.Itbis);
        Assert.Equal(224.20m, linea.TotalLinea);
    }

    [Fact]
    public void Calcular_AdmiteLineaConTasaCero()
    {
        var resultado = CalculadoraFactura.Calcular(
        [
            new LineaFacturaEntrada(
                null,
                "Producto exento",
                3m,
                50m,
                0m,
                0m)
        ]);

        Assert.Equal(150m, resultado.Subtotal);
        Assert.Equal(0m, resultado.ItbisTotal);
        Assert.Equal(150m, resultado.Total);
    }

    [Fact]
    public void Calcular_RedondeaImportesMonetariosPorLinea()
    {
        var resultado = CalculadoraFactura.Calcular(
        [
            new LineaFacturaEntrada(
                null,
                "Servicio",
                1m,
                1.25m,
                0m,
                18m)
        ]);

        Assert.Equal(0.23m, resultado.ItbisTotal);
        Assert.Equal(1.48m, resultado.Total);
    }

    [Fact]
    public void Calcular_SumaLosImportesDeTodasLasLineas()
    {
        var resultado = CalculadoraFactura.Calcular(
        [
            new LineaFacturaEntrada(null, "Servicio A", 1m, 100m, 0m, 18m),
            new LineaFacturaEntrada(null, "Servicio B", 2m, 50m, 5m, 18m)
        ]);

        Assert.Equal(200m, resultado.Subtotal);
        Assert.Equal(5m, resultado.DescuentoTotal);
        Assert.Equal(35.10m, resultado.ItbisTotal);
        Assert.Equal(230.10m, resultado.Total);
        Assert.Equal(2, resultado.Lineas.Count);
    }

    [Fact]
    public void Calcular_RechazaUnaListaSinLineas()
    {
        Assert.Throws<ArgumentException>(
            () => CalculadoraFactura.Calcular([]));
    }

    [Fact]
    public void Calcular_RechazaCantidadCeroOCantidadNegativa()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => CalculadoraFactura.Calcular(
            [
                new LineaFacturaEntrada(null, "Servicio", 0m, 100m, 0m, 18m)
            ]));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => CalculadoraFactura.Calcular(
            [
                new LineaFacturaEntrada(null, "Servicio", -1m, 100m, 0m, 18m)
            ]));
    }

    [Fact]
    public void Calcular_RechazaDescuentoMayorQueElSubtotal()
    {
        Assert.Throws<ArgumentException>(
            () => CalculadoraFactura.Calcular(
            [
                new LineaFacturaEntrada(null, "Servicio", 1m, 100m, 100.01m, 18m)
            ]));
    }

    [Fact]
    public void Calcular_RechazaTasaItbisFueraDelRangoPermitido()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => CalculadoraFactura.Calcular(
            [
                new LineaFacturaEntrada(null, "Servicio", 1m, 100m, 0m, -1m)
            ]));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => CalculadoraFactura.Calcular(
            [
                new LineaFacturaEntrada(null, "Servicio", 1m, 100m, 0m, 100.01m)
            ]));
    }

    [Fact]
    public void Aplicar_ActualizaFacturaYConservaElTenantEnLosDetalles()
    {
        var empresaId = Guid.NewGuid();
        var factura = new Factura
        {
            EmpresaId = empresaId,
            NumeroInterno = "BORRADOR-001"
        };

        var resultado = CalculadoraFactura.Aplicar(
            factura,
        [
            new LineaFacturaEntrada(
                Guid.NewGuid(),
                "Servicio de soporte",
                2m,
                100m,
                10m,
                18m)
        ]);

        var detalle = Assert.Single(factura.Detalles);

        Assert.Equal(200m, factura.Subtotal);
        Assert.Equal(10m, factura.DescuentoTotal);
        Assert.Equal(34.20m, factura.ItbisTotal);
        Assert.Equal(224.20m, factura.Total);
        Assert.Equal(empresaId, detalle.EmpresaId);
        Assert.Equal(factura.Id, detalle.FacturaId);
        Assert.Equal(factura.Id, detalle.Factura?.Id);
        Assert.Equal(resultado.Total, factura.Total);
    }

    [Fact]
    public void Aplicar_NoPermiteModificarUnaFacturaEmitida()
    {
        var factura = new Factura
        {
            Estado = EstadoFactura.Emitida,
            Total = 120m
        };

        Assert.Throws<InvalidOperationException>(
            () => CalculadoraFactura.Aplicar(
                factura,
            [
                new LineaFacturaEntrada(null, "Servicio", 1m, 100m, 0m, 18m)
            ]));

        Assert.Equal(120m, factura.Total);
        Assert.Empty(factura.Detalles);
    }

    [Fact]
    public void Calcular_RechazaDescripcionVaciaYLarga()
    {
        Assert.Throws<ArgumentException>(
            () => CalculadoraFactura.Calcular(
            [
                new LineaFacturaEntrada(null, " ", 1m, 100m, 0m, 18m)
            ]));

        Assert.Throws<ArgumentException>(
            () => CalculadoraFactura.Calcular(
            [
                new LineaFacturaEntrada(null, new string('A', 251), 1m, 100m, 0m, 18m)
            ]));
    }
}
