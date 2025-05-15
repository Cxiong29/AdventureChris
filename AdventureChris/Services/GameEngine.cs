using AdventureChris.Data;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdventureChris.Services;

    public class GameEngine
    {
        private readonly Menu _menu;
        private readonly GameContext _gameContext;
        private readonly AdventureChrisGame _adventureGame;
    

    public GameEngine(Menu menu, GameContext gameContext)
        { 
            _menu = menu;
            _gameContext = gameContext;
        }

        public void Run()
        {
            _menu.Show();
        }

    
     
}