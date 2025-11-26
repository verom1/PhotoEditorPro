using Microsoft.EntityFrameworkCore;
using ImageEditor.Core.Entities;

namespace ImageEditor.Core.Data // <--- ВАЖЛИВО
{
    public class LocalDbContext : DbContext
    {
        // Переконайтеся, що клас User та Project існують в папці Entities
        public DbSet<User> Users { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ImageLayer> Layers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=local_editor.db");
        }
    }
}