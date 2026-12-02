using Microsoft.EntityFrameworkCore;
using Serilog;
namespace MyWebApiAPP.Models{
     public class AppDbContext:DbContext{
        public DbSet<SubjectMark> SubMark { get; set; }
        public DbSet<Product> Product { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlite("Data Source=Markdb.db");
            optionsBuilder.UseSqlite("Data Source=Markdb.db").LogTo(Console.WriteLine, LogLevel.Information);
        }
        
    }
}