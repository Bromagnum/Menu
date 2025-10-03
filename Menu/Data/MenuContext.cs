using Menu.Models;
using Microsoft.EntityFrameworkCore;

namespace Menu.Data;

public class MenuContext: DbContext
{
    public MenuContext(DbContextOptions<MenuContext> options) : base(options)
    {


    }
   public DbSet<Dish> Dishes { get; set; }
    public DbSet<Ingredients> Ingredients { get; set; }
    public DbSet<DishIngredient> DishIngredients { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DishIngredient>().HasKey(di => new
        {
            di.DishId,
            di.IngredientId

        });

        modelBuilder.Entity<DishIngredient>()
            .HasOne(di => di.Dish)
            .WithMany(d => d.DishIngredients)
            .HasForeignKey(di => di.DishId);
        modelBuilder.Entity<DishIngredient>().
            HasOne(di => di.Ingredient).
            WithMany(di => di.DishIngredients).HasForeignKey(di => di.IngredientId);

        modelBuilder.Entity<Dish>().HasData(new Dish
        {
            Id = 1,
            Name = "Margarita",
            Price = 7.50,
            ImageUrl= "https://www.google.com/url?sa=i&url=https%3A%2F%2Fwww.petitegourmets.com%2Ftr%2Fyemek-tarifleri%2Fev-yapimi-margarita-pizza&psig=AOvVaw0t8nvn9nojl8ha7afFBXQm&ust=1759580303571000&source=images&cd=vfe&opi=89978449&ved=0CBUQjRxqFwoTCPDUucqBiJADFQAAAAAdAAAAABAE"

        });
        modelBuilder.Entity<Ingredients>().HasData(new Ingredients
        {
            Id = 1,
            Name = "Domates Sosu"


        }, new Ingredients
        {
            Id = 2,
            Name = "Mozerella "


        });

        modelBuilder.Entity<DishIngredient>().HasData(new DishIngredient { DishId =1, IngredientId =1 }, new DishIngredient { DishId = 1, IngredientId = 2 });
        
        base.OnModelCreating(modelBuilder);
    }

   
}
