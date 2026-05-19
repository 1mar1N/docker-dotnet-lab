var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () =>
{
    return $"Current server time: {DateTime.Now}";
});

app.Run();