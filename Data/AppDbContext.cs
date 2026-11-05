using Microsoft.EntityFrameworkCore;
using Cauldron.Models;

namespace Cauldron.Data
{
  public class AppDbContext : DbContext
  {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<User> Users => Set<User>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Pantry> Pantries => Set<Pantry>();
    public DbSet<PantryIngredient> PantryIngredients => Set<PantryIngredient>();
    public DbSet<RecipeIngredient> RecipeIngredients => Set<RecipeIngredient>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);

      modelBuilder.Entity<User>()
        .HasMany(u => u.Recipes)
        .WithOne(r => r.User)
        .HasForeignKey(r => r.UserId)
        .OnDelete(DeleteBehavior.Cascade);

      modelBuilder.Entity<RecipeIngredient>()
        .HasKey(ri => new { ri.RecipeId});

      modelBuilder.Entity<Recipe>()
      .OwnsMany(r => r.Ingredients, builder =>
      {
      builder.ToJson();
      });

      modelBuilder.Entity<PantryIngredient>()
        .HasKey(pi => new {pi.PantryId});

      modelBuilder.Entity<PantryIngredient>()
        .HasOne(pi => pi.Pantry)
        .WithMany(p => p.PantryIngredients)
        .HasForeignKey(pi => pi.PantryId);
    }

  }
}
