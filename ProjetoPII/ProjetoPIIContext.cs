using Microsoft.EntityFrameworkCore;

public class ProjetoPIIContext(DbContextOptions<ProjetoPIIContext> options) : DbContext(options)
{
    public DbSet<ProjetoPII.Models.Produto> Produto { get; set; } = default!;
}
