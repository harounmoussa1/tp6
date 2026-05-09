using Microsoft.EntityFrameworkCore;

namespace SchoolAPI.Models;

public class SchoolDbContext : DbContext
{
    public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options) { }

    public DbSet<School> Schools { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<School>().HasData(
            new School
            {
                Id = 1,
                Name = "Lycée Pilote de Sousse",
                Sections = "Sciences, Maths, Lettres",
                Director = "Ahmed Ben Ali",
                Rating = 4.8,
                WebSite = "https://lycee-pilote-sousse.tn"
            },
            new School
            {
                Id = 2,
                Name = "Collège Ibn Khaldoun",
                Sections = "Sciences, Technologie",
                Director = "Fatima Mansouri",
                Rating = 4.2,
                WebSite = "https://college-ibn-khaldoun.tn"
            },
            new School
            {
                Id = 3,
                Name = "École Primaire El Amal",
                Sections = "Primaire",
                Director = "Mohamed Trabelsi",
                Rating = 3.9,
                WebSite = null
            }
        );
    }
}
