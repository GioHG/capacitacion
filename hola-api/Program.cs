var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    message = "Hola automatizacion",
    app = "hola-api",
    branch = "hector",
    utc = DateTime.UtcNow
}));

app.MapGet("/web", () =>
{
    const string html = """
    <!doctype html>
    <html lang="es">
    <head>
        <meta charset="utf-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1" />
        <title>Hola API</title>
    </head>
    <body>
        <h1>Hola automatizacion</h1>
        <p>Imagen desde httpbin:</p>
        <img src="https://httpbin.org/image/png" alt="Imagen httpbin" />
    </body>
    </html>
    """;

    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    utc = DateTime.UtcNow
}));

app.Run();
