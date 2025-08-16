using Arbresoft.Homebox.Client.Domain;
using Microsoft.EntityFrameworkCore;

namespace Arbresoft.Homebox.Client.Infrastructure;

public class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        
        var sqlitePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
            @"Arbresoft\HomeboxClient"); 
        Directory.CreateDirectory(sqlitePath); 
        var fileName = $"{sqlitePath}\\homebox.db"; 
        if (!File.Exists(fileName)) 
            File.Create(fileName); 
        
        optionsBuilder.UseSqlite($"Data Source={fileName}");
    }
    
    public virtual DbSet<Setting> Settings { get; set; }
}