var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello from Adios ASP.NET Core");
app.MapGet("/healthz", () => Results.Ok(new { ok = true }));

app.Run();
