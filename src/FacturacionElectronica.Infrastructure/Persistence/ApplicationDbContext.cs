using FacturacionElectronica.Domain.Entities;
using FacturacionElectronica.Infrastructure.Security;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FacturacionElectronica.Infrastructure.Persistence;

public sealed class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<UsuarioSistema, RolSistema, Guid>(options)
{
    public DbSet<Empresa> Empresas => Set<Empresa>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Factura> Facturas => Set<Factura>();
    public DbSet<DetalleFactura> DetallesFactura => Set<DetalleFactura>();
    public DbSet<ComprobanteElectronico> ComprobantesElectronicos => Set<ComprobanteElectronico>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UsuarioSistema>(entity =>
        {
            entity.HasOne(usuario => usuario.Empresa)
                .WithMany()
                .HasForeignKey(usuario => usuario.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(usuario => usuario.EmpresaId);
        });

        modelBuilder.Entity<Empresa>(entity =>
        {
            entity.ToTable("Empresas");
            entity.HasKey(empresa => empresa.Id);
            entity.Property(empresa => empresa.RazonSocial).HasMaxLength(200).IsRequired();
            entity.Property(empresa => empresa.NombreComercial).HasMaxLength(150);
            entity.Property(empresa => empresa.Rnc).HasMaxLength(9).IsRequired();
            entity.Property(empresa => empresa.CodigoMoneda).HasMaxLength(3).IsRequired();
            entity.Property(empresa => empresa.Correo).HasMaxLength(254);
            entity.Property(empresa => empresa.Telefono).HasMaxLength(30);
            entity.HasIndex(empresa => empresa.Rnc).IsUnique();
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("Clientes");
            entity.HasKey(cliente => cliente.Id);
            entity.Property(cliente => cliente.Identificacion).HasMaxLength(20).IsRequired();
            entity.Property(cliente => cliente.Nombre).HasMaxLength(200).IsRequired();
            entity.Property(cliente => cliente.Correo).HasMaxLength(254);
            entity.Property(cliente => cliente.Telefono).HasMaxLength(30);
            entity.Property(cliente => cliente.Direccion).HasMaxLength(300);
            entity.HasIndex(cliente => new { cliente.EmpresaId, cliente.Identificacion }).IsUnique();
            entity.HasOne<Empresa>().WithMany().HasForeignKey(cliente => cliente.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.ToTable("Productos");
            entity.HasKey(producto => producto.Id);
            entity.Property(producto => producto.Codigo).HasMaxLength(50).IsRequired();
            entity.Property(producto => producto.Nombre).HasMaxLength(200).IsRequired();
            entity.Property(producto => producto.UnidadMedida).HasMaxLength(10).IsRequired();
            entity.Property(producto => producto.PrecioUnitario).HasPrecision(18, 4);
            entity.Property(producto => producto.TasaItbis).HasPrecision(9, 4);
            entity.HasIndex(producto => new { producto.EmpresaId, producto.Codigo }).IsUnique();
            entity.HasOne<Empresa>().WithMany().HasForeignKey(producto => producto.EmpresaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Factura>(entity =>
        {
            entity.ToTable("Facturas");
            entity.HasKey(factura => factura.Id);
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
            entity.HasOne(factura => factura.Cliente).WithMany().HasForeignKey(factura => factura.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(factura => factura.Detalles).WithOne(detalle => detalle.Factura)
                .HasForeignKey(detalle => detalle.FacturaId).OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(factura => factura.ComprobantesElectronicos).WithOne(comprobante => comprobante.Factura)
                .HasForeignKey(comprobante => comprobante.FacturaId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DetalleFactura>(entity =>
        {
            entity.ToTable("DetallesFactura");
            entity.HasKey(detalle => detalle.Id);
            entity.Property(detalle => detalle.Descripcion).HasMaxLength(250).IsRequired();
            entity.Property(detalle => detalle.Cantidad).HasPrecision(18, 4);
            entity.Property(detalle => detalle.PrecioUnitario).HasPrecision(18, 4);
            entity.Property(detalle => detalle.Descuento).HasPrecision(18, 2);
            entity.Property(detalle => detalle.TasaItbis).HasPrecision(9, 4);
            entity.Property(detalle => detalle.Subtotal).HasPrecision(18, 2);
            entity.Property(detalle => detalle.Itbis).HasPrecision(18, 2);
            entity.Property(detalle => detalle.TotalLinea).HasPrecision(18, 2);
            entity.HasOne<Producto>().WithMany().HasForeignKey(detalle => detalle.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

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
        });
    }
}
