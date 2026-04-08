using GameStore.Endpoints;
using GameStore.Data;



var builder = WebApplication.CreateBuilder(args);


builder.Services.AddValidation();

builder.AddGameStoreDb();

var app = builder.Build();

app.MapGamesEndpoints();
app.MapGenresEndpoints();

app.MigrateDatabase();
app.SeedDatabase();


app.Run();
