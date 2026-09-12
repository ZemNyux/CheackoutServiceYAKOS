using YAKOS.BLL;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<INumberService, NumberService>();

builder.Services.AddOpenApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var numberService = scope.ServiceProvider.GetRequiredService<INumberService>();
    numberService.PrintNumber();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/", (INumberService numberService) =>
{
    numberService.PrintNumber();
    return Results.Ok("12");
});

app.Run();