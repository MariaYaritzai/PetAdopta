using Microsoft.EntityFrameworkCore;

namespace PetAdopta.Models;

public partial class PetAdoptaContext : DbContext
{
    public PetAdoptaContext()
    {
    }

    public PetAdoptaContext(
        DbContextOptions<PetAdoptaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Adoptantes> Adoptantes { get; set; }

    public virtual DbSet<Mascotas> Mascotas { get; set; }

    public virtual DbSet<Perro> Perros { get; set; }

    public virtual DbSet<Gato> Gatos { get; set; }

    public virtual DbSet<SolicitudesAdopcion> SolicitudesAdopcion
    {
        get; set;
    }

    /// Esta configuracion es un poco diferente a la vista en clase porque
    /// trabajamos una base de datos en un equipo windows
    /// y la app en otro
    protected override void OnConfiguring(
    DbContextOptionsBuilder optionsBuilder)
{
    if (!optionsBuilder.IsConfigured)
    {
        optionsBuilder.UseSqlServer(
            "Server=tcp:100.66.241.103,1433;" +
            "Database=PetAdoptDB;" +
            "User Id=appmaui;" +
            "Password=Maui#2026;" +
            "Encrypt=True;" +
            "TrustServerCertificate=True;" +
            "Connect Timeout=15;"
        );
    }
}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Adoptantes>(entity =>
        {
            entity.HasKey(e => e.IdAdoptante)
                .HasName("PK_Adoptant_98A656C12A2E4FB0");

            entity.HasIndex(
                    e => e.Correo,
                    "UQ_Adoptant_60695A19EA58FE5E")
                .IsUnique();

            entity.Property(e => e.Correo)
                .HasMaxLength(150);

            entity.Property(e => e.Direccion)
                .HasMaxLength(250);

            entity.Property(e => e.Nombre)
                .HasMaxLength(150);

            entity.Property(e => e.Telefono)
                .HasMaxLength(20);
        });

        modelBuilder.Entity<Mascotas>(entity =>
        {
            entity.HasKey(e => e.IdMascota)
                .HasName("PK_Mascotas_5C9C26F09514E22C");

            entity.Property(e => e.Descripcion)
                .HasMaxLength(500);

            entity.Property(e => e.Edad)
                .HasColumnType("decimal(18, 0)");

            entity.Property(e => e.Especie)
                .HasMaxLength(20);

            entity.Property(e => e.Estado)
                .HasMaxLength(20)
                .HasDefaultValue("Disponible");

            entity.Property(e => e.Nombre)
                .HasMaxLength(100);

            entity.Property(e => e.Raza)
                .HasMaxLength(100);

            entity.Property(e => e.Sexo)
                .HasMaxLength(15);

            entity.HasDiscriminator<string>(m => m.Especie)
                .HasValue<Perro>("Perro")
                .HasValue<Gato>("Gato");
        });

        modelBuilder.Entity<Perro>();
        modelBuilder.Entity<Gato>();

        modelBuilder.Entity<SolicitudesAdopcion>(entity =>
        {
            entity.HasKey(e => e.IdSolicitud)
                .HasName("PK_Solicitu_36899CEF477E532A");

            entity.Property(e => e.Comentarios)
                .HasMaxLength(500);

            entity.Property(e => e.EstadoSolicitud)
                .HasMaxLength(20)
                .HasDefaultValue("Pendiente");

            entity.Property(e => e.FechaSolicitud)
                .HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.IdAdoptanteNavigation)
                .WithMany(p => p.SolicitudesAdopcion)
                .HasForeignKey(d => d.IdAdoptante)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName(
                    "FK_SolicitudIdAdo_6E01572D");

            entity.HasOne(d => d.IdMascotaNavigation)
                .WithMany(p => p.SolicitudesAdopcion)
                .HasForeignKey(d => d.IdMascota)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName(
                    "FK_SolicitudIdMas_6D0D32F4");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}