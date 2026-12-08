using FacturacionElectronica.Application.Abstractions;
using FacturacionElectronica.Domain.Entities;
using FacturacionElectronica.Infrastructure.Security;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FacturacionElectronica.Infrastructure.Persistence;

public sealed class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    ICurrentTenant currentTenant)
    : IdentityDbContext<UsuarioSistema, RolSistema, Guid>(options)
{
    public Guid? EmpresaActualId => currentTenant.EmpresaId;

    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Sucursal> Sucursales => Set<Sucursal>();
    public DbSet<UsuarioEmpresa> UsuariosEmpresas => Set<UsuarioEmpresa>();
    public DbSet<SuscripcionEmpresa> SuscripcionesEmpresas => Set<SuscripcionEmpresa>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Factura> Facturas => Set<Factura>();
    public DbSet<DetalleFactura> DetallesFactura => Set<DetalleFactura>();
    public DbSet<ComprobanteElectronico> ComprobantesElectronicos => Set<ComprobanteElectronico>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigurarUsuarios(modelBuilder);
        ConfigurarEmpresas(modelBuilder);
        ConfigurarSucursales(modelBuilder);
        ConfigurarMembresias(modelBuilder);
        ConfigurarSuscripciones(modelBuilder);
        ConfigurarClientes(modelBuilder);
        ConfigurarProductos(modelBuilder);
        ConfigurarFacturas(modelBuilder);
        ConfigurarDetallesFactura(modelBuilder);
        ConfigurarComprobantes(modelBuilder);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        InvalidarSesionesPorCambiosDeMembresia();
        ValidarAislamientoDeEmpresa();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        await InvalidarSesionesPorCambiosDeMembresiaAsync(cancellationToken);
        ValidarAislamientoDeEmpresa();
        return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void InvalidarSesionesPorCambiosDeMembresia()
    {
        var usuarioIds = ChangeTracker.Entries<UsuarioEmpresa>()
            .Where(entry => entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(entry => entry.Entity.UsuarioId)
            .Distinct()
            .ToArray();

        foreach (var usuarioId in usuarioIds)
        {
            var usuario = Users.Local.FirstOrDefault(candidate => candidate.Id == usuarioId)
                ?? Users.IgnoreQueryFilters().FirstOrDefault(candidate => candidate.Id == usuarioId);

            if (usuario is not null)
            {
                usuario.SecurityStamp = Guid.NewGuid().ToString("N");
            }
        }
    }

    private async Task InvalidarSesionesPorCambiosDeMembresiaAsync(CancellationToken cancellationToken)
    {
        var usuarioIds = ChangeTracker.Entries<UsuarioEmpresa>()
            .Where(entry => entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(entry => entry.Entity.UsuarioId)
            .Distinct()
            .ToArray();

        if (usuarioIds.Length == 0)
        {
            return;
        }

        var usuarios = await Users
            .Where(usuario => usuarioIds.Contains(usuario.Id))
            .ToListAsync(cancellationToken);

        foreach (var usuario in usuarios)
        {
            usuario.SecurityStamp = Guid.NewGuid().ToString("N");
        }
    }

    private void ValidarAislamientoDeEmpresa()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State is EntityState.Detached or EntityState.Unchanged)
            {
                continue;
            }

            if (entry.Entity is Empresa empresa)
            {
                if (entry.State == EntityState.Added && !currentTenant.EsAdministradorPlataforma)
                {
                    throw new UnauthorizedAccessException(
                        "Solo un proceso autorizado de plataforma puede crear empresas.");
                }

                if (entry.State is EntityState.Modified or EntityState.Deleted &&
                    !currentTenant.EsAdministradorPlataforma &&
                    currentTenant.EmpresaId != empresa.Id)
                {
                    throw new UnauthorizedAccessException(
                        "No puedes modificar informacion de otra empresa.");
                }

                continue;
            }

            var tenantProperty = entry.Metadata.FindProperty(nameof(Cliente.EmpresaId));

            if (tenantProperty is null)
            {
                continue;
            }

            if (currentTenant.EsAdministradorPlataforma)
            {
                continue;
            }

            if (!currentTenant.EstaInicializado ||
                currentTenant.EmpresaId is not Guid empresaActual)
            {
                throw new UnauthorizedAccessException(
                    "No existe un contexto de empresa autenticado para esta operacion.");
            }

            var entityEmpresaId = entry.Property(tenantProperty.Name).CurrentValue;

            if (entityEmpresaId is not Guid empresaEntidad || empresaEntidad != empresaActual)
            {
                throw new UnauthorizedAccessException(
                    "La operacion intenta acceder a datos de una empresa diferente.");
            }
        }
    }

    private void ConfigurarUsuarios(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UsuarioSistema>(entity =>
        {
            entity.Property(usuario => usuario.EmpresaActivaId);
            entity.HasOne<Empresa>()
                .WithMany()
                .HasForeignKey(usuario => usuario.EmpresaActivaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(usuario => usuario.EmpresaActivaId);
        });
    }

    private void ConfigurarEmpresas(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.ToTable("Empresas", table =>
            {
                table.HasCheckConstraint("CK_Empresas_Rnc_Longitud", "LEN([Rnc]) = 9");
            });

            entity.HasKey(empresa => empresa.Id);
            entity.Property(empresa => empresa.RazonSocial).HasMaxLength(200).IsRequired();
            entity.Property(empresa => empresa.NombreComercial).HasMaxLength(150);
            entity.Property(empresa => empresa.Rnc).HasMaxLength(9).IsRequired();
            entity.Property(empresa => empresa.CodigoMoneda).HasMaxLength(3).IsRequired();
            entity.Property(empresa => empresa.Correo).HasMaxLength(254);
            entity.Property(empresa => empresa.Telefono).HasMaxLength(30);
            entity.Property(empresa => empresa.Estado).IsRequired();
            entity.Property(empresa => empresa.Plan).IsRequired();
            entity.HasIndex(empresa => empresa.Rnc).IsUnique();
            entity.HasQueryFilter(empresa =>
                EmpresaActualId.HasValue && empresa.Id == EmpresaActualId.Value);
        });
    }

    private void ConfigurarSucursales(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Sucursal>(entity =>
        {
            entity.ToTable("Sucursales");
            entity.HasKey(sucursal => sucursal.Id);
            entity.Property(sucursal => sucursal.Codigo).HasMaxLength(20).IsRequired();
            entity.Property(sucursal => sucursal.Nombre).HasMaxLength(150).IsRequired();
            entity.Property(sucursal => sucursal.Direccion).HasMaxLength(300);
            entity.Property(sucursal => sucursal.Telefono).HasMaxLength(30);
            entity.HasIndex(sucursal => new { sucursal.EmpresaId, sucursal.Codigo }).IsUnique();
            entity.HasIndex(sucursal => new { sucursal.EmpresaId, sucursal.EsPrincipal })
                .HasFilter("[EsPrincipal] = 1")
                .IsUnique();
            entity.HasOne<Empresa>().WithMany().HasForeignKey(sucursal => sucursal.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(sucursal =>
                EmpresaActualId.HasValue && sucursal.EmpresaId == EmpresaActualId.Value);
        });
    }

    private void ConfigurarMembresias(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UsuarioEmpresa>(entity =>
        {
            entity.ToTable("UsuariosEmpresas");
            entity.HasKey(membership => membership.Id);
            entity.Property(membership => membership.Rol).IsRequired();
            entity.HasIndex(membership => new { membership.EmpresaId, membership.UsuarioId })
                .IsUnique();
            entity.HasOne(membership => membership.Empresa)
                .WithMany()
                .HasForeignKey(membership => membership.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<UsuarioSistema>()
                .WithMany(usuario => usuario.Empresas)
                .HasForeignKey(membership => membership.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(membership =>
                EmpresaActualId.HasValue && membership.EmpresaId == EmpresaActualId.Value);
        });
    }

    private void ConfigurarSuscripciones(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SuscripcionEmpresa>(entity =>
        {
            entity.ToTable("SuscripcionesEmpresas", table =>
            {
                table.HasCheckConstraint("CK_Suscripciones_MaximoUsuarios", "[MaximoUsuarios] > 0");
            });
            entity.HasKey(subscription => subscription.Id);
            entity.Property(subscription => subscription.Plan).IsRequired();
            entity.HasIndex(subscription => new { subscription.EmpresaId, subscription.Activa });
            entity.HasOne<Empresa>().WithMany().HasForeignKey(subscription => subscription.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(subscription =>
                EmpresaActualId.HasValue && subscription.EmpresaId == EmpresaActualId.Value);
        });
    }

    private void ConfigurarClientes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Clientes");
            entity.HasKey(cliente => cliente.Id);
            entity.HasAlternateKey(cliente => new { cliente.EmpresaId, cliente.Id });
            entity.Property(cliente => cliente.Identificacion).HasMaxLength(20).IsRequired();
            entity.Property(cliente => cliente.Nombre).HasMaxLength(200).IsRequired();
            entity.Property(cliente => cliente.Correo).HasMaxLength(254);
            entity.Property(cliente => cliente.Telefono).HasMaxLength(30);
            entity.Property(cliente => cliente.Direccion).HasMaxLength(300);
            entity.HasIndex(cliente => new { cliente.EmpresaId, cliente.Identificacion }).IsUnique();
            entity.HasOne<Empresa>().WithMany().HasForeignKey(cliente => cliente.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(cliente =>
                EmpresaActualId.HasValue && cliente.EmpresaId == EmpresaActualId.Value);
        });
    }

    private void ConfigurarProductos(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos", table =>
            {
                table.HasCheckConstraint("CK_Productos_Precio", "[PrecioUnitario] >= 0");
                table.HasCheckConstraint("CK_Productos_Itbis", "[TasaItbis] >= 0 AND [TasaItbis] <= 100");
            });
            entity.HasKey(producto => producto.Id);
            entity.HasAlternateKey(producto => new { producto.EmpresaId, producto.Id });
            entity.Property(producto => producto.Codigo).HasMaxLength(50).IsRequired();
            entity.Property(producto => producto.Nombre).HasMaxLength(200).IsRequired();
            entity.Property(producto => producto.UnidadMedida).HasMaxLength(10).IsRequired();
            entity.Property(producto => producto.PrecioUnitario).HasPrecision(18, 4);
            entity.Property(producto => producto.TasaItbis).HasPrecision(9, 4);
            entity.HasIndex(producto => new { producto.EmpresaId, producto.Codigo }).IsUnique();
            entity.HasOne<Empresa>().WithMany().HasForeignKey(producto => producto.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(producto =>
                EmpresaActualId.HasValue && producto.EmpresaId == EmpresaActualId.Value);
        });
    }

    private void ConfigurarFacturas(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Factura>(entity =>
        {
            entity.ToTable("Facturas", table =>
            {
                table.HasCheckConstraint("CK_Facturas_Totales_NoNegativos",
                    "[Subtotal] >= 0 AND [DescuentoTotal] >= 0 AND [ItbisTotal] >= 0 AND [Total] >= 0");
            });
            entity.HasKey(factura => factura.Id);
            entity.HasAlternateKey(factura => new { factura.EmpresaId, factura.Id });
            entity.Property(factura => factura.NumeroInterno).HasMaxLength(50).IsRequired();
            entity.Property(factura => factura.CodigoMoneda).HasMaxLength(3).IsRequired();
            entity.Property(factura => factura.Subtotal).HasPrecision(18, 2);
            entity.Property(factura => factura.DescuentoTotal).HasPrecision(18, 2);
            entity.Property(factura => factura.ItbisTotal).HasPrecision(18, 2);
            entity.Property(factura => factura.Total).HasPrecision(18, 2);
            entity.Property(factura => factura.RowVersion).IsRowVersion();
            entity.HasIndex(factura => new { factura.EmpresaId, factura.NumeroInterno }).IsUnique();
            entity.HasOne<Empresa>().WithMany().HasForeignKey(factura => factura.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(factura => factura.Cliente)
                .WithMany()
                .HasForeignKey(factura => new { factura.EmpresaId, factura.ClienteId })
                .HasPrincipalKey(cliente => new { cliente.EmpresaId, cliente.Id })
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(factura => factura.Detalles)
                .WithOne(detalle => detalle.Factura)
                .HasForeignKey(detalle => new { detalle.EmpresaId, detalle.FacturaId })
                .HasPrincipalKey(factura => new { factura.EmpresaId, factura.Id })
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(factura => factura.ComprobantesElectronicos)
                .WithOne(comprobante => comprobante.Factura)
                .HasForeignKey(comprobante => new { comprobante.EmpresaId, comprobante.FacturaId })
                .HasPrincipalKey(factura => new { factura.EmpresaId, factura.Id })
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(factura =>
                EmpresaActualId.HasValue && factura.EmpresaId == EmpresaActualId.Value);
        });
    }

    private void ConfigurarDetallesFactura(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DetalleFactura>(entity =>
        {
            entity.ToTable("DetallesFactura", table =>
            {
                table.HasCheckConstraint("CK_DetallesFactura_Cantidad", "[Cantidad] > 0");
                table.HasCheckConstraint("CK_DetallesFactura_Valores",
                    "[PrecioUnitario] >= 0 AND [Descuento] >= 0 AND [Itbis] >= 0 AND [Subtotal] >= 0 AND [TotalLinea] >= 0");
            });
            entity.HasKey(detalle => detalle.Id);
            entity.Property(detalle => detalle.Descripcion).HasMaxLength(250).IsRequired();
            entity.Property(detalle => detalle.Cantidad).HasPrecision(18, 4);
            entity.Property(detalle => detalle.PrecioUnitario).HasPrecision(18, 4);
            entity.Property(detalle => detalle.Descuento).HasPrecision(18, 2);
            entity.Property(detalle => detalle.TasaItbis).HasPrecision(9, 4);
            entity.Property(detalle => detalle.Subtotal).HasPrecision(18, 2);
            entity.Property(detalle => detalle.Itbis).HasPrecision(18, 2);
            entity.Property(detalle => detalle.TotalLinea).HasPrecision(18, 2);
            entity.HasOne<Producto>()
                .WithMany()
                .HasForeignKey(detalle => new { detalle.EmpresaId, detalle.ProductoId })
                .HasPrincipalKey(producto => new { producto.EmpresaId, producto.Id })
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(detalle =>
                EmpresaActualId.HasValue && detalle.EmpresaId == EmpresaActualId.Value);
        });
    }

    private void ConfigurarComprobantes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ComprobanteElectronico>(entity =>
        {
            entity.ToTable("ComprobantesElectronicos");
            entity.HasKey(comprobante => comprobante.Id);
            entity.Property(comprobante => comprobante.NumeroEcf).HasMaxLength(13).IsRequired();
            entity.Property(comprobante => comprobante.CodigoSeguimiento).HasMaxLength(100);
            entity.Property(comprobante => comprobante.HashDocumento).HasMaxLength(128);
            entity.HasIndex(comprobante => new { comprobante.EmpresaId, comprobante.NumeroEcf }).IsUnique();
            entity.HasOne<Empresa>().WithMany().HasForeignKey(comprobante => comprobante.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasQueryFilter(comprobante =>
                EmpresaActualId.HasValue && comprobante.EmpresaId == EmpresaActualId.Value);
        });
    }
}
