using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Endpoints;
using MicroserviceSongV5.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Cada solicitud recibe su DbContext y repositorio desde el contenedor de DI.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SongDatabase")));
builder.Services.AddScoped<SongRepository>();
builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, context, cancellationToken) =>
{
    document.Info.Title = "PoliMusic Axel Manotoa - Minimal API";
    document.Info.Version = "v1";
    return Task.CompletedTask;
}));

var app = builder.Build();

// Swagger UI permite ejecutar las operaciones documentadas durante el desarrollo.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "PoliMusic Minimal API v1"));
}

app.MapSongEndpoints();
app.Run();