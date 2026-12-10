using Microsoft.EntityFrameworkCore;

public class Tabiolo_Activity_2Context(DbContextOptions<Tabiolo_Activity_2Context> options) : DbContext(options)
{
    public DbSet<Tabiolo_Activity_2.Models.User> User { get; set; } = default!;
}
