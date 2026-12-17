using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

public class SongRepository(SongDbContext db) : ISongRepository
{
    public Task<List<Song>> ReadAsync(CancellationToken cancellationToken) =>
        db.Songs.AsNoTracking().OrderBy(song => song.Id).ToListAsync(cancellationToken);

    public Task<Song?> ReadByIdAsync(int id, CancellationToken cancellationToken) =>
        db.Songs.AsNoTracking().SingleOrDefaultAsync(song => song.Id == id, cancellationToken);

    public async Task<Song> CreateAsync(Song song, CancellationToken cancellationToken)
    {
        // SQL Server genera la identidad y EF la devuelve en song.Id.
        song.Id = 0;
        db.Songs.Add(song);
        await db.SaveChangesAsync(cancellationToken);
        return song;
    }

    public async Task<bool> UpdateAsync(int id, Song song, CancellationToken cancellationToken)
    {
        var existing = await db.Songs.FindAsync([id], cancellationToken);
        if (existing is null) return false;

        existing.Name = song.Name;
        existing.Path = song.Path;
        existing.Plays = song.Plays;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var existing = await db.Songs.FindAsync([id], cancellationToken);
        if (existing is null) return false;

        db.Songs.Remove(existing);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
}