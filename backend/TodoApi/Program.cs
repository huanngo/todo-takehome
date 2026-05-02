var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => "todo api");
app.Run();
