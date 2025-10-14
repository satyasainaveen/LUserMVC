using LUserMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace LUserMVC.Dal
{
    public class LoginUserContext : DbContext
    {
        public LoginUserContext() : base()
        {
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=LoginUser;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<LoginUser>().ToTable("LoginUser");
        }

        public DbSet<LoginUser> LoginUsers { get; set; }
    }
}
