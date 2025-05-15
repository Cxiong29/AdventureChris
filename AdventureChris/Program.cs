using Microsoft.Extensions.DependencyInjection;
using AdventureChris.Services;
using AdventureChris.Data;
using AdventureChris;
using AdventureChris.Models;


namespace AdventureChris;

public static class Program
{
    private static void Main(string[] args)
    {
     
        var serviceCollection = new ServiceCollection();
        Startup.ConfigureServices(serviceCollection);

        var serviceProvider = serviceCollection.BuildServiceProvider();

        var menu = serviceProvider.GetService<Menu>();

        var gameEngine = serviceProvider.GetService<GameEngine>();
        gameEngine?.Run();

        var adventureGame = serviceProvider.GetService<AdventureChrisGame>();
        adventureGame?.Run();

        //UseAbilities();
    }
    private static void UseAbilities()
    {
        var scream = new Ability
        {
            Name = "Scream",
            Description = "A loud scream that terrifies enemies.",
            Attack = 3,
            
        };
        Console.WriteLine($"Ability used: {scream.Name} - {scream.Description} (Power: {scream.Attack})");
    }

}