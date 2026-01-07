using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Web_RM.Models;                       //intermediare entre c# et  base de donnes sql

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)//////
    {
    }
    public DbSet<Project> Projets { get; set; }//TABLE PROJET 
    public DbSet<Competence> Competences { get; set; }//TABLE COMPETENCES
    public DbSet<Message> Messages { get; set; }//TABLE MESSAGES
    public DbSet<Entreprise> Entrepises { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)//Configure les tables complexes du système de Login/Mot de passe de Microsoft
    {
        base.OnModelCreating(builder);
    }
}