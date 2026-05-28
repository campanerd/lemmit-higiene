using LemmitHigiene.App.configuration;
using Microsoft.EntityFrameworkCore;

namespace LemmitHigiene.App.infra.db;

public partial class AppDbContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder) { }

    public static AppDbContext criar()
    {
        var variables = new Variables();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(variables.ConnectionString)
            .Options;
        return new AppDbContext(options);
    }
}
