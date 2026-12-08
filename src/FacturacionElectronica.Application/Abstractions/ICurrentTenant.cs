namespace FacturacionElectronica.Application.Abstractions;

public interface ICurrentTenant
{
    Guid? EmpresaId { get; }
    bool EsAdministradorPlataforma { get; }
    bool EstaInicializado { get; }

    ValueTask InicializarAsync(CancellationToken cancellationToken = default);
}
