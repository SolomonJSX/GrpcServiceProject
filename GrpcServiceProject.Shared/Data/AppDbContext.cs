using Microsoft.EntityFrameworkCore;

namespace GrpcServiceProject.Shared.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students { get; set; }
}