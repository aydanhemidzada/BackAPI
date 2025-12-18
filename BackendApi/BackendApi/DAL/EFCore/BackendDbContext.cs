using Microsoft.EntityFrameworkCore;

using BackendApi.Entities;
namespace BackendApi.DAL.EFCore

{
    public class BackendDbContext:DbContext
    {
        public BackendDbContext(DbContextOptions<BackendDbContext> options) : base(options) 
        { 
        
        }

        public DbSet<Person>People { get; set; }

    }
}
