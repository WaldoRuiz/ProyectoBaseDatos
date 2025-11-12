using BibliotecaEscolarB.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace BibliotecaEscolarB.Model;

public partial class ModelContext : DbContext
{
    public ModelContext()
    {
    }

    public ModelContext(DbContextOptions<ModelContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Asistentesevento> Asistenteseventos { get; set; }

    public virtual DbSet<Auditoria> Auditorias { get; set; }

    public virtual DbSet<Autore> Autores { get; set; }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Detallespedido> Detallespedidos { get; set; }

    public virtual DbSet<Editoriale> Editoriales { get; set; }

    public virtual DbSet<Ejemplare> Ejemplares { get; set; }

    public virtual DbSet<Espaciosestudio> Espaciosestudios { get; set; }

    public virtual DbSet<Estanteria> Estanterias { get; set; }

    public virtual DbSet<Evento> Eventos { get; set; }

    public virtual DbSet<Libro> Libros { get; set; }

    public virtual DbSet<Localizacionlibro> Localizacionlibros { get; set; }

    public virtual DbSet<Materialesdigitale> Materialesdigitales { get; set; }

    public virtual DbSet<Multa> Multas { get; set; }

    public virtual DbSet<Notificacione> Notificaciones { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Pedido> Pedidos { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<Personal> Personals { get; set; }

    public virtual DbSet<Prestamo> Prestamos { get; set; }

    public virtual DbSet<Prestamosdigitale> Prestamosdigitales { get; set; }

    public virtual DbSet<Proveedore> Proveedores { get; set; }

    public virtual DbSet<Renovacione> Renovaciones { get; set; }

    public virtual DbSet<Reserva> Reservas { get; set; }

    public virtual DbSet<Reservasespacio> Reservasespacios { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Sala> Salas { get; set; }

    public virtual DbSet<Sancione> Sanciones { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<VEjemplaresDisponible> VEjemplaresDisponibles { get; set; }

    public virtual DbSet<VEstadisticasPersona> VEstadisticasPersonas { get; set; }

    public virtual DbSet<VEstadisticasPrestamo> VEstadisticasPrestamos { get; set; }

    public virtual DbSet<VLibrosCompleto> VLibrosCompletos { get; set; }

    public virtual DbSet<VMultasPendiente> VMultasPendientes { get; set; }

    public virtual DbSet<VPersonasCompleta> VPersonasCompletas { get; set; }

    public virtual DbSet<VPopularidadLibro> VPopularidadLibros { get; set; }

    public virtual DbSet<VPrestamosActivo> VPrestamosActivos { get; set; }


    public virtual DbSet<VSancionesActiva> VSancionesActivas { get; set; }

    public virtual DbSet<VUsuariosCompleto> VUsuariosCompletos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseOracle("User Id=C##BibliotecaEscolar;Password=123456;Data Source=localhost:1521/xe;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //// Registrar el tipo que se usa solo para consultas SQL
        //modelBuilder.Entity<NombreCompletoResult>().HasNoKey();
        //modelBuilder
        //    .HasDefaultSchema("C##BIBLIOTECAESCOLAR")
        //    .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<Asistentesevento>(entity =>
        {
            entity.HasKey(e => e.IdAsistente).HasName("SYS_C008539");

            entity.ToTable("ASISTENTESEVENTOS");

            entity.Property(e => e.IdAsistente)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_ASISTENTE");
            entity.Property(e => e.EventoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("EVENTO_ID");
            entity.Property(e => e.PersonaId)
                .HasColumnType("NUMBER")
                .HasColumnName("PERSONA_ID");

            entity.HasOne(d => d.Evento).WithMany(p => p.Asistenteseventos)
                .HasForeignKey(d => d.EventoId)
                .HasConstraintName("FK_ASISTENTE_EVENTO");

            entity.HasOne(d => d.Persona).WithMany(p => p.Asistenteseventos)
                .HasForeignKey(d => d.PersonaId)
                .HasConstraintName("FK_ASISTENTE_PERSONA");
        });

        modelBuilder.Entity<Auditoria>(entity =>
        {
            entity.HasKey(e => e.IdAuditoria).HasName("SYS_C008558");

            entity.ToTable("AUDITORIAS");

            entity.Property(e => e.IdAuditoria)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_AUDITORIA");
            entity.Property(e => e.Fecha)
                .HasPrecision(6)
                .HasDefaultValueSql("SYSTIMESTAMP")
                .HasColumnName("FECHA");
            entity.Property(e => e.Operacion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OPERACION");
            entity.Property(e => e.TablaAfectada)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TABLA_AFECTADA");
            entity.Property(e => e.UsuarioId)
                .HasColumnType("NUMBER")
                .HasColumnName("USUARIO_ID");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Auditoria)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_AUDITORIA_USUARIO");
        });

        modelBuilder.Entity<Autore>(entity =>
        {
            entity.HasKey(e => e.IdAutor).HasName("SYS_C008478");

            entity.ToTable("AUTORES");

            entity.Property(e => e.IdAutor)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_AUTOR");
            entity.Property(e => e.Nacionalidad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NACIONALIDAD");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("SYS_C008498");

            entity.ToTable("CATEGORIAS");

            entity.Property(e => e.IdCategoria)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_CATEGORIA");
            entity.Property(e => e.Descripcion)
                .HasColumnType("CLOB")
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
        });

        modelBuilder.Entity<Detallespedido>(entity =>
        {
            entity.HasKey(e => e.IdDetallePedido).HasName("SYS_C008554");

            entity.ToTable("DETALLESPEDIDO");

            entity.Property(e => e.IdDetallePedido)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_DETALLE_PEDIDO");
            entity.Property(e => e.Cantidad)
                .HasColumnType("NUMBER")
                .HasColumnName("CANTIDAD");
            entity.Property(e => e.LibroId)
                .HasColumnType("NUMBER")
                .HasColumnName("LIBRO_ID");
            entity.Property(e => e.PedidoId)
                .HasColumnType("NUMBER")
                .HasColumnName("PEDIDO_ID");
            entity.Property(e => e.Precio)
                .HasColumnType("NUMBER(10,2)")
                .HasColumnName("PRECIO");

            entity.HasOne(d => d.Libro).WithMany(p => p.Detallespedidos)
                .HasForeignKey(d => d.LibroId)
                .HasConstraintName("FK_DETALLE_PEDIDO_LIBRO");

            entity.HasOne(d => d.Pedido).WithMany(p => p.Detallespedidos)
                .HasForeignKey(d => d.PedidoId)
                .HasConstraintName("FK_DETALLE_PEDIDO_PEDIDO");
        });

        modelBuilder.Entity<Editoriale>(entity =>
        {
            entity.HasKey(e => e.IdEditorial).HasName("SYS_C008480");

            entity.ToTable("EDITORIALES");

            entity.Property(e => e.IdEditorial)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_EDITORIAL");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Pais)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PAIS");
        });

        modelBuilder.Entity<Ejemplare>(entity =>
        {
            entity.HasKey(e => e.IdEjemplar).HasName("SYS_C008504");

            entity.ToTable("EJEMPLARES");

            entity.HasIndex(e => e.CodigoBarras, "SYS_C008505").IsUnique();

            entity.Property(e => e.IdEjemplar)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_EJEMPLAR");
            entity.Property(e => e.Activo)
                .HasDefaultValueSql("1")
                .HasColumnType("NUMBER(1)")
                .HasColumnName("ACTIVO");
            entity.Property(e => e.CodigoBarras)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CODIGO_BARRAS");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("'DISPONIBLE'")
                .HasColumnName("ESTADO");
            entity.Property(e => e.FechaAdquisicion)
                .HasDefaultValueSql("SYSDATE")
                .HasColumnType("DATE")
                .HasColumnName("FECHA_ADQUISICION");
            entity.Property(e => e.LibroId)
                .HasColumnType("NUMBER")
                .HasColumnName("LIBRO_ID");
            entity.Property(e => e.NumeroEjemplar)
                .HasColumnType("NUMBER")
                .HasColumnName("NUMERO_EJEMPLAR");

            entity.HasOne(d => d.Libro).WithMany(p => p.Ejemplares)
                .HasForeignKey(d => d.LibroId)
                .HasConstraintName("FK_EJEMPLAR_LIBRO");
        });

        modelBuilder.Entity<Espaciosestudio>(entity =>
        {
            entity.HasKey(e => e.IdEspacio).HasName("SYS_C008528");

            entity.ToTable("ESPACIOSESTUDIO");

            entity.Property(e => e.IdEspacio)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_ESPACIO");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("'DISPONIBLE'")
                .HasColumnName("ESTADO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.SalaId)
                .HasColumnType("NUMBER")
                .HasColumnName("SALA_ID");

            entity.HasOne(d => d.Sala).WithMany(p => p.Espaciosestudios)
                .HasForeignKey(d => d.SalaId)
                .HasConstraintName("FK_ESPACIO_SALA");
        });

        modelBuilder.Entity<Estanteria>(entity =>
        {
            entity.HasKey(e => e.IdEstanteria).HasName("SYS_C008487");

            entity.ToTable("ESTANTERIAS");

            entity.HasIndex(e => e.CodigoEstanteria, "SYS_C008488").IsUnique();

            entity.Property(e => e.IdEstanteria)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_ESTANTERIA");
            entity.Property(e => e.CodigoEstanteria)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CODIGO_ESTANTERIA");
            entity.Property(e => e.Descripcion)
                .HasColumnType("CLOB")
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.Pasillo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PASILLO");
        });

        modelBuilder.Entity<Evento>(entity =>
        {
            entity.HasKey(e => e.IdEvento).HasName("SYS_C008536");

            entity.ToTable("EVENTOS");

            entity.Property(e => e.IdEvento)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_EVENTO");
            entity.Property(e => e.Activo)
                .HasDefaultValueSql("1")
                .HasColumnType("NUMBER(1)")
                .HasColumnName("ACTIVO");
            entity.Property(e => e.Fecha)
                .HasPrecision(6)
                .ValueGeneratedOnAdd()
                .HasColumnName("FECHA");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.SalaId)
                .HasColumnType("NUMBER")
                .HasColumnName("SALA_ID");

            entity.HasOne(d => d.Sala).WithMany(p => p.Eventos)
                .HasForeignKey(d => d.SalaId)
                .HasConstraintName("FK_EVENTO_SALA");
        });

        modelBuilder.Entity<Libro>(entity =>
        {
            entity.HasKey(e => e.IdLibro).HasName("SYS_C008483");

            entity.ToTable("LIBROS");

            entity.Property(e => e.IdLibro)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_LIBRO");
            entity.Property(e => e.Activo)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("1")
                .HasColumnType("NUMBER(1)")
                .HasColumnName("ACTIVO");
            entity.Property(e => e.AñoPublicacion)
                .HasColumnType("NUMBER")
                .HasColumnName("AÑO_PUBLICACION");
            entity.Property(e => e.EditorialId)
                .HasColumnType("NUMBER")
                .HasColumnName("EDITORIAL_ID");
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("TITULO");

            entity.HasOne(d => d.Editorial).WithMany(p => p.Libros)
                .HasForeignKey(d => d.EditorialId)
                .HasConstraintName("FK_LIBRO_EDITORIAL");

            entity.HasMany(d => d.Autors).WithMany(p => p.Libros)
                .UsingEntity<Dictionary<string, object>>(
                    "Librosautore",
                    r => r.HasOne<Autore>().WithMany()
                        .HasForeignKey("AutorId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_LA_AUTOR"),
                    l => l.HasOne<Libro>().WithMany()
                        .HasForeignKey("LibroId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_LA_LIBRO"),
                    j =>
                    {
                        j.HasKey("LibroId", "AutorId").HasName("PK_LIBROS_AUTORES");
                        j.ToTable("LIBROSAUTORES");
                        j.IndexerProperty<decimal>("LibroId")
                            .HasColumnType("NUMBER")
                            .HasColumnName("LIBRO_ID");
                        j.IndexerProperty<decimal>("AutorId")
                            .HasColumnType("NUMBER")
                            .HasColumnName("AUTOR_ID");
                    });

            entity.HasMany(d => d.Categoria).WithMany(p => p.Libros)
                .UsingEntity<Dictionary<string, object>>(
                    "Libroscategoria",
                    r => r.HasOne<Categoria>().WithMany()
                        .HasForeignKey("CategoriaId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_LC_CATEGORIA"),
                    l => l.HasOne<Libro>().WithMany()
                        .HasForeignKey("LibroId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_LC_LIBRO"),
                    j =>
                    {
                        j.HasKey("LibroId", "CategoriaId").HasName("PK_LIBROS_CATEGORIAS");
                        j.ToTable("LIBROSCATEGORIAS");
                        j.IndexerProperty<decimal>("LibroId")
                            .HasColumnType("NUMBER")
                            .HasColumnName("LIBRO_ID");
                        j.IndexerProperty<decimal>("CategoriaId")
                            .HasColumnType("NUMBER")
                            .HasColumnName("CATEGORIA_ID");
                    });
        });

        modelBuilder.Entity<Localizacionlibro>(entity =>
        {
            entity.HasKey(e => e.IdLocalizacion).HasName("SYS_C008490");

            entity.ToTable("LOCALIZACIONLIBROS");

            entity.HasIndex(e => e.LibroId, "SYS_C008491").IsUnique();

            entity.Property(e => e.IdLocalizacion)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_LOCALIZACION");
            entity.Property(e => e.EstanteriaId)
                .HasColumnType("NUMBER")
                .HasColumnName("ESTANTERIA_ID");
            entity.Property(e => e.LibroId)
                .HasColumnType("NUMBER")
                .HasColumnName("LIBRO_ID");
            entity.Property(e => e.Nivel)
                .HasColumnType("NUMBER")
                .HasColumnName("NIVEL");
            entity.Property(e => e.Posicion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("POSICION");
            entity.Property(e => e.Seccion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SECCION");

            entity.HasOne(d => d.Estanteria).WithMany(p => p.Localizacionlibros)
                .HasForeignKey(d => d.EstanteriaId)
                .HasConstraintName("FK_LOCALIZACION_ESTANTERIA");

            entity.HasOne(d => d.Libro).WithOne(p => p.Localizacionlibro)
                .HasForeignKey<Localizacionlibro>(d => d.LibroId)
                .HasConstraintName("FK_LOCALIZACION_LIBRO");
        });

        modelBuilder.Entity<Materialesdigitale>(entity =>
        {
            entity.HasKey(e => e.IdMaterial).HasName("SYS_C008543");

            entity.ToTable("MATERIALESDIGITALES");

            entity.Property(e => e.IdMaterial)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_MATERIAL");
            entity.Property(e => e.Activo)
                .HasDefaultValueSql("1\n")
                .HasColumnType("NUMBER(1)")
                .HasColumnName("ACTIVO");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TIPO");
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("TITULO");
            entity.Property(e => e.Url)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("URL");
        });

        modelBuilder.Entity<Multa>(entity =>
        {
            entity.HasKey(e => e.IdMulta).HasName("SYS_C008520");

            entity.ToTable("MULTAS");

            entity.Property(e => e.IdMulta)
                //.ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_MULTA");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValueSql("'PENDIENTE'")
                .HasColumnName("ESTADO");
            entity.Property(e => e.FechaGeneracion)
                .HasDefaultValueSql("SYSDATE")
                .HasColumnType("DATE")
                .HasColumnName("FECHA_GENERACION");
            entity.Property(e => e.Monto)
                //.ValueGeneratedOnAdd()
                .HasColumnType("NUMBER(10,2)")
                .HasColumnName("MONTO");
            entity.Property(e => e.PrestamoId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("PRESTAMO_ID");

            entity.HasOne(d => d.Prestamo).WithMany(p => p.Multa)
                .HasForeignKey(d => d.PrestamoId)
                .HasConstraintName("FK_MULTA_PRESTAMO");
        });

        modelBuilder.Entity<Notificacione>(entity =>
        {
            entity.HasKey(e => e.IdNotificacion).HasName("SYS_C008561");

            entity.ToTable("NOTIFICACIONES");

            entity.Property(e => e.IdNotificacion)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_NOTIFICACION");
            entity.Property(e => e.Fecha)
                .HasPrecision(6)
                .HasDefaultValueSql("SYSTIMESTAMP")
                .HasColumnName("FECHA");
            entity.Property(e => e.Leida)
                .HasDefaultValueSql("0")
                .HasColumnType("NUMBER(1)")
                .HasColumnName("LEIDA");
            entity.Property(e => e.Mensaje)
                .HasColumnType("CLOB")
                .HasColumnName("MENSAJE");
            entity.Property(e => e.UsuarioId)
                .HasColumnType("NUMBER")
                .HasColumnName("USUARIO_ID");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Notificaciones)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_NOTIFICACION_USUARIO");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("SYS_C008523");

            entity.ToTable("PAGOS");

            entity.Property(e => e.IdPago)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_PAGO");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("SYSDATE")
                .HasColumnType("DATE")
                .HasColumnName("FECHA");
            entity.Property(e => e.MontoPagado)
                .HasColumnType("NUMBER(10,2)")
                .HasColumnName("MONTO_PAGADO");
            entity.Property(e => e.MultaId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("MULTA_ID");

            entity.HasOne(d => d.Multa).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.MultaId)
                .HasConstraintName("FK_PAGO_MULTA");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.IdPedido).HasName("SYS_C008551");

            entity.ToTable("PEDIDOS");

            entity.Property(e => e.IdPedido)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_PEDIDO");
            entity.Property(e => e.Fecha)
                .HasColumnType("DATE")
                .HasColumnName("FECHA");
            entity.Property(e => e.ProveedorId)
                .HasColumnType("NUMBER")
                .HasColumnName("PROVEEDOR_ID");
            entity.Property(e => e.Total)
                .HasColumnType("NUMBER(10,2)")
                .HasColumnName("TOTAL");

            entity.HasOne(d => d.Proveedor).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.ProveedorId)
                .HasConstraintName("FK_PEDIDO_PROVEEDOR");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.IdPersona).HasName("SYS_C008469");

            entity.ToTable("PERSONAS");

            entity.HasIndex(e => e.Carnet, "SYS_C008470").IsUnique();

            entity.Property(e => e.IdPersona)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_PERSONA");
            entity.Property(e => e.Activo)
                .HasDefaultValueSql("1\n")
                .HasColumnType("NUMBER(1)")
                .HasColumnName("ACTIVO");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("APELLIDO");
            entity.Property(e => e.Carnet)
                .HasMaxLength(50)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("CARNET");
            entity.Property(e => e.GradoDepartamento)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("GRADO_DEPARTAMENTO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TIPO");
        });

        modelBuilder.Entity<Personal>(entity =>
        {
            entity.HasKey(e => e.IdPersonal).HasName("SYS_C008472");

            entity.ToTable("PERSONAL");

            entity.Property(e => e.IdPersonal)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_PERSONAL");
            entity.Property(e => e.FechaContratacion)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_CONTRATACION");
            entity.Property(e => e.Puesto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PUESTO");
            entity.Property(e => e.UsuarioId)
                .HasColumnType("NUMBER")
                .HasColumnName("USUARIO_ID");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Personals)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_PERSONAL_USUARIO");
        });

        modelBuilder.Entity<Prestamo>(entity =>
        {
            entity.HasKey(e => e.IdPrestamo).HasName("SYS_C008508");

            entity.ToTable("PRESTAMOS");

            entity.Property(e => e.IdPrestamo)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_PRESTAMO");
            entity.Property(e => e.EjemplarId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("EJEMPLAR_ID");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("'ACTIVO'")
                .HasColumnName("ESTADO");
            entity.Property(e => e.FechaDevolucion)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_DEVOLUCION");
            entity.Property(e => e.FechaInicio)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_INICIO");
            entity.Property(e => e.PersonaId)
                .HasColumnType("NUMBER")
                .HasColumnName("PERSONA_ID");
            entity.Property(e => e.UsuarioId)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("USUARIO_ID");

            entity.HasOne(d => d.Ejemplar).WithMany(p => p.Prestamos)
                .HasForeignKey(d => d.EjemplarId)
                .HasConstraintName("FK_PRESTAMO_EJEMPLAR");

            entity.HasOne(d => d.Persona).WithMany(p => p.Prestamos)
                .HasForeignKey(d => d.PersonaId)
                .HasConstraintName("FK_PRESTAMO_PERSONA");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Prestamos)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_PRESTAMO_USUARIO");
        });

        modelBuilder.Entity<Prestamosdigitale>(entity =>
        {
            entity.HasKey(e => e.IdPrestamoDigital).HasName("SYS_C008545");

            entity.ToTable("PRESTAMOSDIGITALES");

            entity.Property(e => e.IdPrestamoDigital)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_PRESTAMO_DIGITAL");
            entity.Property(e => e.FechaFin)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_FIN");
            entity.Property(e => e.FechaInicio)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_INICIO");
            entity.Property(e => e.MaterialId)
                .HasColumnType("NUMBER")
                .HasColumnName("MATERIAL_ID");
            entity.Property(e => e.PersonaId)
                .HasColumnType("NUMBER")
                .HasColumnName("PERSONA_ID");

            entity.HasOne(d => d.Material).WithMany(p => p.Prestamosdigitales)
                .HasForeignKey(d => d.MaterialId)
                .HasConstraintName("FK_PRESTAMO_DIGITAL_MATERIAL");

            entity.HasOne(d => d.Persona).WithMany(p => p.Prestamosdigitales)
                .HasForeignKey(d => d.PersonaId)
                .HasConstraintName("FK_PRESTAMO_DIGITAL_PERSONA");
        });

        modelBuilder.Entity<Proveedore>(entity =>
        {
            entity.HasKey(e => e.IdProveedor).HasName("SYS_C008549");

            entity.ToTable("PROVEEDORES");

            entity.Property(e => e.IdProveedor)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_PROVEEDOR");
            entity.Property(e => e.Activo)
                .HasDefaultValueSql("1\n")
                .HasColumnType("NUMBER(1)")
                .HasColumnName("ACTIVO");
            entity.Property(e => e.Contacto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CONTACTO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
        });

        modelBuilder.Entity<Renovacione>(entity =>
        {
            entity.HasKey(e => e.IdRenovacion).HasName("SYS_C008513");

            entity.ToTable("RENOVACIONES");

            entity.Property(e => e.IdRenovacion)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_RENOVACION");
            entity.Property(e => e.FechaRenovacion)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_RENOVACION");
            entity.Property(e => e.PrestamoId)
                .HasColumnType("NUMBER")
                .HasColumnName("PRESTAMO_ID");

            entity.HasOne(d => d.Prestamo).WithMany(p => p.Renovaciones)
                .HasForeignKey(d => d.PrestamoId)
                .HasConstraintName("FK_RENOVACION_PRESTAMO");
        });

        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.HasKey(e => e.IdReserva).HasName("SYS_C008516");

            entity.ToTable("RESERVAS");

            entity.Property(e => e.IdReserva)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_RESERVA");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ESTADO");
            entity.Property(e => e.Fecha)
                .HasColumnType("DATE")
                .HasColumnName("FECHA");
            entity.Property(e => e.LibroId)
                .HasColumnType("NUMBER")
                .HasColumnName("LIBRO_ID");
            entity.Property(e => e.PersonaId)
                .HasColumnType("NUMBER")
                .HasColumnName("PERSONA_ID");

            entity.HasOne(d => d.Libro).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.LibroId)
                .HasConstraintName("FK_RESERVA_LIBRO");

            entity.HasOne(d => d.Persona).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.PersonaId)
                .HasConstraintName("FK_RESERVA_PERSONA");
        });

        modelBuilder.Entity<Reservasespacio>(entity =>
        {
            entity.HasKey(e => e.IdReservaEspacio).HasName("SYS_C008531");

            entity.ToTable("RESERVASESPACIOS");

            entity.Property(e => e.IdReservaEspacio)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_RESERVA_ESPACIO");
            entity.Property(e => e.EspacioId)
                .HasColumnType("NUMBER")
                .HasColumnName("ESPACIO_ID");
            entity.Property(e => e.FechaHora)
                .HasPrecision(6)
                .HasColumnName("FECHA_HORA");
            entity.Property(e => e.PersonaId)
                .HasColumnType("NUMBER")
                .HasColumnName("PERSONA_ID");
            entity.Property(e => e.UsuarioId)
                .HasColumnType("NUMBER")
                .HasColumnName("USUARIO_ID");

            entity.HasOne(d => d.Espacio).WithMany(p => p.Reservasespacios)
                .HasForeignKey(d => d.EspacioId)
                .HasConstraintName("FK_RESERVA_ESPACIO_ESPACIO");

            entity.HasOne(d => d.Persona).WithMany(p => p.Reservasespacios)
                .HasForeignKey(d => d.PersonaId)
                .HasConstraintName("FK_RESERVA_ESPACIO_PERSONA");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Reservasespacios)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_RESERVA_ESPACIO_USUARIO");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("SYS_C008459");

            entity.ToTable("ROLES");

            entity.Property(e => e.IdRol)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_ROL");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DESCRIPCION");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
        });

        modelBuilder.Entity<Sala>(entity =>
        {
            entity.HasKey(e => e.IdSala).HasName("SYS_C008526");

            entity.ToTable("SALAS");

            entity.Property(e => e.IdSala)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_SALA");
            entity.Property(e => e.Capacidad)
                .HasColumnType("NUMBER")
                .HasColumnName("CAPACIDAD");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
        });

        modelBuilder.Entity<Sancione>(entity =>
        {
            entity.HasKey(e => e.IdSancion).HasName("SYS_C008475");

            entity.ToTable("SANCIONES");

            entity.Property(e => e.IdSancion)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_SANCION");
            entity.Property(e => e.FechaFin)
                .ValueGeneratedOnAdd()
                .HasColumnType("DATE")
                .HasColumnName("FECHA_FIN");
            entity.Property(e => e.FechaInicio)
                .ValueGeneratedOnAdd()
                .HasColumnType("DATE")
                .HasColumnName("FECHA_INICIO");
            entity.Property(e => e.Motivo)
                .HasColumnType("CLOB")
                .HasColumnName("MOTIVO");
            entity.Property(e => e.PersonaId)
                .HasColumnType("NUMBER")
                .HasColumnName("PERSONA_ID");

            entity.HasOne(d => d.Persona).WithMany(p => p.Sanciones)
                .HasForeignKey(d => d.PersonaId)
                .HasConstraintName("FK_SANCION_PERSONA");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("SYS_C008461");

            entity.ToTable("USUARIOS");

            entity.HasIndex(e => e.Email, "SYS_C008462").IsUnique();

            entity.Property(e => e.IdUsuario)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_USUARIO");
            entity.Property(e => e.Activo)
                .HasDefaultValueSql("1")
                .HasColumnType("NUMBER(1)")
                .HasColumnName("ACTIVO");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("APELLIDO");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false)
                .ValueGeneratedOnAdd()
                .HasColumnName("EMAIL");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("PASSWORD");
            entity.Property(e => e.RolId)
                .HasColumnType("NUMBER")
                .HasColumnName("ROL_ID");

            entity.HasOne(d => d.Rol).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.RolId)
                .HasConstraintName("FK_USUARIO_ROL");
        });

        modelBuilder.Entity<VEjemplaresDisponible>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_EJEMPLARES_DISPONIBLES");

            entity.Property(e => e.CodigoBarras)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CODIGO_BARRAS");
            entity.Property(e => e.Editorial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EDITORIAL");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ESTADO");
            entity.Property(e => e.EstadoVerificado)
                .IsUnicode(false)
                .HasColumnName("ESTADO_VERIFICADO");
            entity.Property(e => e.IdEjemplar)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_EJEMPLAR");
            entity.Property(e => e.IdLibro)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_LIBRO");
            entity.Property(e => e.NumeroEjemplar)
                .HasColumnType("NUMBER")
                .HasColumnName("NUMERO_EJEMPLAR");
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("TITULO");
        });

        modelBuilder.Entity<VEstadisticasPersona>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_ESTADISTICAS_PERSONAS");

            entity.Property(e => e.Activas)
                .HasColumnType("NUMBER")
                .HasColumnName("ACTIVAS");
            entity.Property(e => e.AvgPrestamosActivos)
                .HasColumnType("NUMBER")
                .HasColumnName("AVG_PRESTAMOS_ACTIVOS");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TIPO");
            entity.Property(e => e.TotalPersonas)
                .HasColumnType("NUMBER")
                .HasColumnName("TOTAL_PERSONAS");
        });

        modelBuilder.Entity<VEstadisticasPrestamo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_ESTADISTICAS_PRESTAMOS");

            entity.Property(e => e.AvgDiasRetraso)
                .HasColumnType("NUMBER")
                .HasColumnName("AVG_DIAS_RETRASO");
            entity.Property(e => e.Año)
                .HasColumnType("NUMBER")
                .HasColumnName("AÑO");
            entity.Property(e => e.Mes)
                .HasColumnType("NUMBER")
                .HasColumnName("MES");
            entity.Property(e => e.Periodo)
                .HasMaxLength(7)
                .IsUnicode(false)
                .HasColumnName("PERIODO");
            entity.Property(e => e.PrestamosActivos)
                .HasColumnType("NUMBER")
                .HasColumnName("PRESTAMOS_ACTIVOS");
            entity.Property(e => e.PrestamosDevueltos)
                .HasColumnType("NUMBER")
                .HasColumnName("PRESTAMOS_DEVUELTOS");
            entity.Property(e => e.PrestamosRetrasados)
                .HasColumnType("NUMBER")
                .HasColumnName("PRESTAMOS_RETRASADOS");
            entity.Property(e => e.TotalPrestamos)
                .HasColumnType("NUMBER")
                .HasColumnName("TOTAL_PRESTAMOS");
        });

        modelBuilder.Entity<VLibrosCompleto>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_LIBROS_COMPLETOS");

            entity.Property(e => e.Autores)
                .IsUnicode(false)
                .HasColumnName("AUTORES");
            entity.Property(e => e.Categorias)
                .IsUnicode(false)
                .HasColumnName("CATEGORIAS");
            entity.Property(e => e.Editorial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EDITORIAL");
            entity.Property(e => e.EjemplaresDisponibles)
                .HasColumnType("NUMBER")
                .HasColumnName("EJEMPLARES_DISPONIBLES");
            entity.Property(e => e.EjemplaresPrestados)
                .HasColumnType("NUMBER")
                .HasColumnName("EJEMPLARES_PRESTADOS");
            entity.Property(e => e.IdLibro)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_LIBRO");
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("TITULO");
            entity.Property(e => e.TotalEjemplares)
                .HasColumnType("NUMBER")
                .HasColumnName("TOTAL_EJEMPLARES");
            entity.Property(e => e.TotalPrestamos)
                .HasColumnType("NUMBER")
                .HasColumnName("TOTAL_PRESTAMOS");
        });

        modelBuilder.Entity<VMultasPendiente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_MULTAS_PENDIENTES");

            entity.Property(e => e.EstadoMulta)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ESTADO_MULTA");
            entity.Property(e => e.FechaDevolucion)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_DEVOLUCION");
            entity.Property(e => e.FechaGeneracion)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_GENERACION");
            entity.Property(e => e.FechaInicio)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_INICIO");
            entity.Property(e => e.IdMulta)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_MULTA");
            entity.Property(e => e.IdPersona)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_PERSONA");
            entity.Property(e => e.Libro)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("LIBRO");
            entity.Property(e => e.Monto)
                .HasColumnType("NUMBER(10,2)")
                .HasColumnName("MONTO");
            entity.Property(e => e.Persona)
                .HasMaxLength(201)
                .IsUnicode(false)
                .HasColumnName("PERSONA");
            entity.Property(e => e.SaldoPendiente)
                .HasColumnType("NUMBER")
                .HasColumnName("SALDO_PENDIENTE");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TIPO");
            entity.Property(e => e.TotalPagado)
                .HasColumnType("NUMBER")
                .HasColumnName("TOTAL_PAGADO");
        });

        modelBuilder.Entity<VPersonasCompleta>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_PERSONAS_COMPLETAS");

            entity.Property(e => e.Activo)
                .HasColumnType("NUMBER(1)")
                .HasColumnName("ACTIVO");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("APELLIDO");
            entity.Property(e => e.Carnet)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CARNET");
            entity.Property(e => e.GradoDepartamento)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("GRADO_DEPARTAMENTO");
            entity.Property(e => e.IdPersona)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_PERSONA");
            entity.Property(e => e.MultaPendiente)
                .HasColumnType("NUMBER")
                .HasColumnName("MULTA_PENDIENTE");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.NombreCompleto)
                .IsUnicode(false)
                .HasColumnName("NOMBRE_COMPLETO");
            entity.Property(e => e.PrestamosActivos)
                .HasColumnType("NUMBER")
                .HasColumnName("PRESTAMOS_ACTIVOS");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TIPO");
        });

        modelBuilder.Entity<VPopularidadLibro>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_POPULARIDAD_LIBROS");

            entity.Property(e => e.IdLibro)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_LIBRO");
            entity.Property(e => e.RatioUso)
                .HasColumnType("NUMBER")
                .HasColumnName("RATIO_USO");
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("TITULO");
            entity.Property(e => e.TotalEjemplares)
                .HasColumnType("NUMBER")
                .HasColumnName("TOTAL_EJEMPLARES");
            entity.Property(e => e.TotalPrestamos)
                .HasColumnType("NUMBER")
                .HasColumnName("TOTAL_PRESTAMOS");
        });

        modelBuilder.Entity<VPrestamosActivo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_PRESTAMOS_ACTIVOS");

            entity.Property(e => e.CodigoBarras)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CODIGO_BARRAS");
            entity.Property(e => e.DiasRetraso)
                .HasColumnType("NUMBER")
                .HasColumnName("DIAS_RETRASO");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ESTADO");
            entity.Property(e => e.EstadoAmpliado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ESTADO_AMPLIADO");
            entity.Property(e => e.FechaDevolucion)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_DEVOLUCION");
            entity.Property(e => e.FechaInicio)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_INICIO");
            entity.Property(e => e.IdEjemplar)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_EJEMPLAR");
            entity.Property(e => e.IdPrestamo)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_PRESTAMO");
            entity.Property(e => e.Libro)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("LIBRO");
            entity.Property(e => e.Persona)
                .HasMaxLength(201)
                .IsUnicode(false)
                .HasColumnName("PERSONA");
            entity.Property(e => e.TipoPersona)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TIPO_PERSONA");
            entity.Property(e => e.UsuarioRegistrador)
                .HasMaxLength(201)
                .IsUnicode(false)
                .HasColumnName("USUARIO_REGISTRADOR");
        });

        

        modelBuilder.Entity<VSancionesActiva>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_SANCIONES_ACTIVAS");

            entity.Property(e => e.Carnet)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CARNET");
            entity.Property(e => e.DiasRestantes)
                .HasColumnType("NUMBER")
                .HasColumnName("DIAS_RESTANTES");
            entity.Property(e => e.EstadoSancion)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("ESTADO_SANCION");
            entity.Property(e => e.FechaFin)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_FIN");
            entity.Property(e => e.FechaInicio)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_INICIO");
            entity.Property(e => e.IdPersona)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_PERSONA");
            entity.Property(e => e.IdSancion)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_SANCION");
            entity.Property(e => e.Motivo)
                .HasColumnType("CLOB")
                .HasColumnName("MOTIVO");
            entity.Property(e => e.PersonaCompleta)
                .HasMaxLength(201)
                .IsUnicode(false)
                .HasColumnName("PERSONA_COMPLETA");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TIPO");
        });

        modelBuilder.Entity<VUsuariosCompleto>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("V_USUARIOS_COMPLETOS");

            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("APELLIDO");
            entity.Property(e => e.DescripcionRol)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DESCRIPCION_ROL");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("EMAIL");
            entity.Property(e => e.FechaContratacion)
                .HasColumnType("DATE")
                .HasColumnName("FECHA_CONTRATACION");
            entity.Property(e => e.IdUsuario)
                .ValueGeneratedOnAdd()
                .HasColumnType("NUMBER")
                .HasColumnName("ID_USUARIO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Puesto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PUESTO");
            entity.Property(e => e.Rol)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ROL");
            entity.Property(e => e.UsuarioActivo)
                .HasColumnType("NUMBER(1)")
                .HasColumnName("USUARIO_ACTIVO");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
