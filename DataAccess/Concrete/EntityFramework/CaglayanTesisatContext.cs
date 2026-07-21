using Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class CaglayanTesisatContext : DbContext
    {
        public CaglayanTesisatContext()
        {
            // Veritabanı dosyası yoksa otomatik olarak sıfırdan oluşturmasını sağlar
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // SQL Server yerine SQLite kullanıyoruz ve dosyayı projenin içine kaydediyoruz
            optionsBuilder.UseSqlite(@"Data Source=..\CaglayanTesisatBot.db");
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<KnowledgeBase> KnowledgeBases { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }
    }
}