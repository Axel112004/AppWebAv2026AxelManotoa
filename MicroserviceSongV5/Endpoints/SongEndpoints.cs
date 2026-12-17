using System.ComponentModel.DataAnnotations;
using MicroserviceSongV5.Models;
using MicroserviceSongV5.Repositories;

namespace MicroserviceSongV5.Endpoints;

public static class SongEndpoints
{
    public static void MapSongEndpoints(this WebApplication app)
    {
        var songs = app.MapGroup("/api/songs").WithTags("Songs");

        songs.MapGet("/", async (SongRepository repository, CancellationToken cancellationToken) =>
            TypedResults.Ok(await repository.ReadAsync(cancellationToken)))
            .WithName("ReadSongs");

        songs.MapGet("/{id:int}", async Task<IResult> (int id, SongRepository repository, CancellationToken cancellationToken) =>
        {
            var song = await repository.ReadByIdAsync(id, cancellationToken);
            return song is null ? Results.NotFound() : Results.Ok(song);
        }).WithName("ReadSongById").Produces<Song>().Produces(404);

        songs.MapPost("/", async Task<IResult> (Song song, SongRepository repository, CancellationToken cancellationToken) =>
        {
            var errors = Validate(song);
            if (errors.Count > 0) return Results.ValidationProblem(errors);

            var created = await repository.CreateAsync(song, cancellationToken);
            return Results.Created($"/api/songs/{created.Id}", created);
        }).WithName("CreateSong").Produces<Song>(201).ProducesValidationProblem();

        songs.MapPut("/{id:int}", async Task<IResult> (int id, Song song, SongRepository repository, CancellationToken cancellationToken) =>
        {
            if (id != song.Id) return Results.BadRequest("El ID de la URL debe coincidir con el cuerpo.");
            var errors = Validate(song);
            if (errors.Count > 0) return Results.ValidationProblem(errors);

            var updated = await repository.UpdateAsync(id, song, cancellationToken);
            return updated ? Results.NoContent() : Results.NotFound();
        }).WithName("UpdateSong").Produces(204).Produces(404).ProducesValidationProblem();

        songs.MapDelete("/{id:int}", async Task<IResult> (int id, SongRepository repository, CancellationToken cancellationToken) =>
        {
            var deleted = await repository.DeleteAsync(id, cancellationToken);
            return deleted ? Results.NoContent() : Results.NotFound();
        }).WithName("DeleteSong").Produces(204).Produces(404);
    }

    private static Dictionary<string, string[]> Validate(Song song)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(song, new ValidationContext(song), results, true);
        return results.SelectMany(result => result.MemberNames.Select(name =>
                new { Name = name, Message = result.ErrorMessage ?? "Valor incorrecto." }))
            .GroupBy(result => result.Name)
            .ToDictionary(group => group.Key, group => group.Select(result => result.Message).ToArray());
    }
}