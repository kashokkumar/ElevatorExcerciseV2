
using Elevator.Web.Hubs;
using Elevator.Application.Services;
using Elevator.Application.Models;
using Microsoft.AspNetCore.SignalR;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ElevatorEngine>();
builder.Services.AddSignalR();
builder.Services.AddRazorPages();

var app = builder.Build();

app.UseStaticFiles();
app.MapRazorPages();
app.MapHub<LiftHub>("/lifthub");

app.MapPost("/call/{floor:int}/{dir}", (int floor, string dir, ElevatorEngine engine) =>
{
    engine.Enqueue(new ElevatorRequest(null, floor));
    return Results.Ok();
});

app.MapPost("/dest/{id:int}/{floor:int}", (int id, int floor, ElevatorEngine engine) =>
{
    engine.Enqueue(new ElevatorRequest(id, floor));
    return Results.Ok();
});

// Background simulation loop
_ = Task.Run(async () =>
{
    var engine = app.Services.GetRequiredService<ElevatorEngine>();
    var hub = app.Services.GetRequiredService<Microsoft.AspNetCore.SignalR.IHubContext<LiftHub>>();

    while (true)
    {
        engine.Tick();
        await hub.Clients.All.SendAsync("update", engine.Cars);
        await Task.Delay(1000);
    }
});

app.Run();
