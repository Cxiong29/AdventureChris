using AdventureChris.Data;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdventureChris.Helpers;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using NReco.Logging.File;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using AdventureChris.Services;
using AdventureChris.Models;

namespace AdventureChris;

public static class Startup
{
    public static void ConfigureServices(IServiceCollection services)
    {
        // Build configuration  
        var configuration = ConfigurationHelper.GetConfiguration();

        // Create and bind FileLoggerOptions  
        var fileLoggerOptions = new NReco.Logging.File.FileLoggerOptions();
        new ConfigureFromConfigurationOptions<NReco.Logging.File.FileLoggerOptions>(
            configuration.GetSection("Logging:File")).Configure(fileLoggerOptions);

        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.ClearProviders();
            loggingBuilder.AddConfiguration(configuration.GetSection("Logging"));

            loggingBuilder.AddConsole();

            var logFileName = "Logs/log.txt";

            loggingBuilder.AddProvider(new FileLoggerProvider(logFileName, fileLoggerOptions));
        });

        services.AddDbContext<GameContext>(options =>
            options
                .UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                .UseLazyLoadingProxies()
        );

        services.AddTransient<Menu>();
        services.AddTransient<GameEngine>();
        services.AddTransient<CharacterMenu>();
        services.AddTransient<CharacterManager>();
        services.AddTransient<RoomMenu>();
        services.AddTransient<AdventureChrisGame>();
    }
}
