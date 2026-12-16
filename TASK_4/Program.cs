using TASK_4.Models;
using TASK_4.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<MoveService>();
builder.Services.AddSingleton<FairPlayService>();
builder.Services.AddSingleton<GameService>();

var app = builder.Build();


var gameService = app.Services.CreateScope()
    .ServiceProvider.GetRequiredService<GameService>();

GameRound round = gameService.CreateRound();

Console.WriteLine($"Round ID: {round.Id}");
Console.WriteLine($"Computer move: {round.ComputerMove.Name}");
Console.WriteLine($"HMAC: {round.Hmac}");



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.MapControllers();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
