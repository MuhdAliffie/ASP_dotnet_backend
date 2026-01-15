using System;
using GameStore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.API.Data;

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
        // var connString = "Data Source=GameStore.db"; //connection string hardcoded which is bad
        var connString = builder.Configuration.GetConnectionString("GameStore"); //read configuration from appsettings.json
        // export ConnectionStrings__GameStore="Data Source=GameStore.db" <- type this to set environment without having to adjust appsettings.json
        // but if terminal is killed, then this environment is gone and return to reading appsettings.json
        // $env:ConnectionStrings__GameStore="Data Source=GameStore.db" <- in powershell

        // builder.Services.AddScoped<GameStoreContext>();
        // DbContext has a Scoped service lifetime:
        // 1. It ensures that a new instance of DbContext is created per request
        // 2. DB Connections are expensive and limited resource
        // 3. DbContext is not thread-safe. Scoped avoids to concurrency issues
        // 4. Makes it easier to manage transactions and ensure data consistency
        // 5. Reusing a DbCOntext instance can lead to increased memory usage

        builder.Services.AddSqlite<GameStoreContext>(
            connString,
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if (!context.Set<Genre>().Any())
                {
                    context.Set<Genre>().AddRange(
                        new Genre { Name = "Fighting" },
                        new Genre { Name = "RPG" },
                        new Genre { Name = "Platformer" },
                        new Genre { Name = "Racing" },
                        new Genre { Name = "Sports" }

                    );

                    context.SaveChanges();
                }
            })
            );

    }
}
