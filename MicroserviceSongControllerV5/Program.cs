using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Registrar las dependencias que reciben los controladores por constructor.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SongDatabase")));
builder.Services.AddScoped<ISongRepository, SongRepository>();
builder.Services.AddControllers();
builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, context, cancellationToken) =>
{
    document.Info.Title = "PoliMusic Axel Manotoa - Controllers";
    document.Info.Version = "v1";
    return Task.CompletedTask;
}));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
        options.SwaggerEndpoint("/openapi/v1.json", "PoliMusic Controllers v1"));
}

app.MapControllers();
app.Run();