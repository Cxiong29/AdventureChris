using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using AdventureChris.Helpers;

namespace AdventureChris.Data
{
    public class GameContextFactory : IDesignTimeDbContextFactory<GameContext>
    {
        public GameContext CreateDbContext(string[] args)
        {
          
            var configuration = ConfigurationHelper.GetConfiguration();

            
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            
            var optionsBuilder = new DbContextOptionsBuilder<GameContext>();
            optionsBuilder.UseSqlServer(connectionString);

            
            return new GameContext(optionsBuilder.Options);
        }
    }
}
