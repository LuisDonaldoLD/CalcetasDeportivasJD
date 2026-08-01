using Microsoft.EntityFrameworkCore;
using CalcetasDeportivasJD.Models;

namespace CalcetasDeportivasJD.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<CarritoItem> CarritoItems { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<PedidoItem> PedidoItems { get; set; }
        public DbSet<Contacto> Contactos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // FECHA FIJA para datos semilla
            var fechaFija = new DateTime(2024, 1, 15, 0, 0, 0, DateTimeKind.Utc);

            // Datos semilla con valores estáticos
            modelBuilder.Entity<Producto>().HasData(

                new Producto
                {
                    Id = 1,
                    Nombre = "Calceta Runner",
                    Descripcion = "Calceta de alto rendimiento con tecnología de compresión y control de humedad. Ideal para corredores de larga distancia.",
                    Precio = 249.99m,
                    Categoria = "Running",
                    Talla = "M",
                    Stock = 150,
                    ImagenUrl = "/images/productos/calceta-runner.jpg",
                    FechaCreacion = fechaFija,
                    Activo = true
                },
                new Producto
                {
                    Id = 2,
                    Nombre = "Calceta Fútbol",
                    Descripcion = "Calceta larga antideslizante con refuerzo en talón y puntera para máximo rendimiento en la cancha.",
                    Precio = 299.99m,
                    Categoria = "Fútbol",
                    Talla = "L",
                    Stock = 100,
                    ImagenUrl = "/images/productos/calceta-futbol.jpg",
                    FechaCreacion = fechaFija,
                    Activo = true
                },
                new Producto
                {
                    Id = 3,
                    Nombre = "Calceta Yoga",
                    Descripcion = "Calceta antiderrapante con diseño ergonómico y suela de silicona para mayor estabilidad en tus posturas.",
                    Precio = 189.99m,
                    Categoria = "Yoga",
                    Talla = "S",
                    Stock = 200,
                    ImagenUrl = "/images/productos/calceta-yoga.jpg",
                    FechaCreacion = fechaFija,
                    Activo = true
                },
                new Producto
                {
                    Id = 4,
                    Nombre = "Calceta CrossFit",
                    Descripcion = "Máxima resistencia y durabilidad para entrenamientos intensos. Costuras reforzadas y secado rápido.",
                    Precio = 279.99m,
                    Categoria = "CrossFit",
                    Talla = "XL",
                    Stock = 75,
                    ImagenUrl = "/images/productos/calceta-crossfit.jpg",
                    FechaCreacion = fechaFija,
                    Activo = true
                },
                new Producto
                {
                    Id = 6,
                    Nombre = "Calceta Basquetbol",
                    Descripcion = "Calceta acolchada de alto rendimiento para jugadores de basquetbol.",
                    Precio = 269.99m,
                    Categoria = "Basquetbol",
                    Talla = "L",
                    Stock = 90,
                    ImagenUrl = "/images/productos/calceta-basquetbol.jpg",
                    FechaCreacion = fechaFija,
                    Activo = true
                },
new Producto
{
    Id = 7,
    Nombre = "Calceta Beisbol",
    Descripcion = "Calceta larga con refuerzo en talón y puntera, ideal para beisbol.",
    Precio = 289.99m,
    Categoria = "Beisbol",
    Talla = "M",
    Stock = 80,
    ImagenUrl = "/images/productos/calceta-beisbol.jpg",
    FechaCreacion = fechaFija,
    Activo = true
},
new Producto
{
    Id = 8,
    Nombre = "Calceta Ciclismo",
    Descripcion = "Calceta ultraligera con compresión graduada para ciclistas.",
    Precio = 329.99m,
    Categoria = "Ciclismo",
    Talla = "S",
    Stock = 70,
    ImagenUrl = "/images/productos/calceta-ciclismo.jpg",
    FechaCreacion = fechaFija,
    Activo = true
},
new Producto
{
    Id = 9,
    Nombre = "Calceta Personalizada JD",
    Descripcion = "Diseña tu propia calceta con tus colores y logotipo.",
    Precio = 199.99m,
    Categoria = "Personalizadas",
    Talla = "Única",
    Stock = 999,
    ImagenUrl = "/images/productos/calceta-personalizada.jpg",
    FechaCreacion = fechaFija,
    Activo = true
},
                new Producto
                {
                    Id = 5,
                    Nombre = "Calceta Trail Runner",
                    Descripcion = "Diseñada para terrenos difíciles con protección adicional contra piedras y escombros. Acolchado extra.",
                    Precio = 319.99m,
                    Categoria = "Trail Running",
                    Talla = "M",
                    Stock = 60,
                    ImagenUrl = "/images/productos/calceta-trail.jpg",
                    FechaCreacion = fechaFija,
                    Activo = true
                }
            );
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Suprimir la advertencia de cambios pendientes en el modelo
            optionsBuilder.ConfigureWarnings(warnings =>
                warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }
    }
}

