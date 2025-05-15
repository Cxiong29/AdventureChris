using AdventureChris.Data;
using AdventureChris.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Services;

public class Menu
{
    private readonly GameContext _gameContext;
    private readonly CharacterMenu _characterMenu;
    private readonly RoomMenu _roomMenu;
    private readonly InventoryMenu _inventoryMenu;
    private readonly GameContext context;
    private readonly IServiceProvider _serviceProvider;
    public Menu(GameContext gameContext, IServiceProvider serviceProvider)
    {
        _gameContext = gameContext;
        _characterMenu = new CharacterMenu(_gameContext);
        _roomMenu = new RoomMenu(_gameContext);
        _inventoryMenu = new InventoryMenu(_gameContext);
        _serviceProvider = serviceProvider;
    }

    public void Show()
    {
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine();
            Console.WriteLine("WELCOME TO ADVENTURE_CHRIS, A GAME OF MONSTERS. NAVIGATE YOUR WAY AROUND THE TOWN...AND KILL?");
            Console.WriteLine();
            Console.ResetColor();
            Console.WriteLine("   MAIN MENU - Choose a selection:");
            Console.WriteLine("1. Characters");
            Console.WriteLine("2. Rooms");
            Console.WriteLine("3. Manage Inventory");
            Console.WriteLine("4. AdventureChrisGame");
            Console.WriteLine("5. Exit");
            Console.Write("Enter your choice: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    _characterMenu.Show();
                    break;
                case "2":
                    _roomMenu.Show();
                    break;
                case "3":
                    _inventoryMenu.Show();
                    break;
                case "4":
                    var game = _serviceProvider.GetService<AdventureChrisGame>(); 
                    game?.Run();
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Invalid option, please try again.");
                    break;
            }
        }
    }
 

    


}
