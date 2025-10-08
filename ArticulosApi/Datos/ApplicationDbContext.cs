using ArticulosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ArticulosApi.Datos
{
    public class ApplicationDbContext : DbContext
    {
        // 🔹 Constructor que recibe las opciones de configuración del contexto
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // 🔹 Aquí se crean las tablas a partir de los modelos
        public DbSet<Articulo> Articulos { get; set; }
    }
}
