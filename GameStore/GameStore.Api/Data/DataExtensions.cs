using System;
using System.Runtime.CompilerServices;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();  
        dbContext.Database.Migrate();
    }

    public static void AddGameStoreDb(this WebApplicationBuilder builder)
    {
        var connString = builder.Configuration.GetConnectionString("GameStore");

        // DbContext has a Scoped service lifetime because:
        // 1. IT ensures that a new instance of DbContext is created per request
        // 2. DB connections are a limited and expensive resource
        // 3. DbContext is not thread-safe. Scoped avoids to concurrency issues
        // 4. Makes it easier to manage transcations and ensure data consistency
        // 5. Resuing a DbContext instance can lead to increased memory usage

        
        builder.Services.AddScoped<GameStoreContext>();
        builder.Services.AddSqlite<GameStoreContext>(connString, optionsAction: Options => Options.UseSeeding((context, _) =>
        {
            if(!context.Set<Genre>().Any())
                {
                    context.Set<Genre>().AddRange(
                        new Genre { Name = "Fighting"},
                        new Genre { Name = "RPG"}, 
                        new Genre { Name = "Platformer"},
                        new Genre { Name = "Rancing"},
                        new Genre { Name = "Sports"}
                    );
                    
                    context.SaveChanges();
                }
            })
        );
    }
}