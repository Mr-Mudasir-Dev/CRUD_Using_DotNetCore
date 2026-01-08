using Microsoft.EntityFrameworkCore;

namespace CRUD.Models
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext>opt) : base(opt) { }
        // Add Crud Model table To Database
        public DbSet <Crud> Cruds { get; set; }
    }
}
