using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

public interface ISongRepository
{
    Task<List<Song>> ReadAsync(CancellationToken cancellationToken);
    Task<Song?> ReadByIdAsync(int id, CancellationToken cancellationToken);
    Task<Song> CreateAsync(Song song, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(int id, Song song, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}