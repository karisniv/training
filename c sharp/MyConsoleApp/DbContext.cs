using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Serilog;

asdfghjkirewscvbnkjgf
namespace learn_new{
     public class AppDbContext:DbContext{
        public DbSet<SubjectMark> SubMark { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
           optionsBuilder.UseSqlite("Data Source=Markdb.db").LogTo(msg => Log.Information($"EF SQL:--{msg}"),
            new[] { DbLoggerCategory.Database.Command.Name}, LogLevel.Information);
        }
        
    }
}