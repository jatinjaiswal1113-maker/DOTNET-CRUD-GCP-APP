using dotnet_crud_gcp_app.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace dotnet_crud_gcp_app.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
    }
}
