using Microsoft.EntityFrameworkCore;
using NumberGuessAPI.Data;
using NumberGuessAPI.Model;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<GameDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));  

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
var scope = app.Services.CreateScope();
var db = scope.ServiceProvider.GetRequiredService<GameDbContext>();

db.Database.EnsureCreated();

bool hasGame = db.GameStates.Any();

if (hasGame == false)
{
    Random random = new Random();
    int number = random.Next(1, 101);

    GameState game = new GameState();
    game.CurrentNumber = number;

    db.GameStates.Add(game);
    db.SaveChanges();
}


app.Run();
