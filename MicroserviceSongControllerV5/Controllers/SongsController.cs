using Microsoft.AspNetCore.Mvc;
using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Repositories;

namespace MicroserviceSongControllerV5.Controllers;

[ApiController]
[Route("api/songs")]
public class SongsController(ISongRepository repository) : ControllerBase
{
    // El contenedor inyecta la implementación registrada de ISongRepository.
    [HttpGet]
    public async Task<ActionResult<List<Song>>> Read(CancellationToken cancellationToken)
    {
        return Ok(await repository.ReadAsync(cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Song>> ReadById(int id, CancellationToken cancellationToken)
    {
        var song = await repository.ReadByIdAsync(id, cancellationToken);
        if (song is null) return NotFound();
        return Ok(song);
    }

    [HttpPost]
    public async Task<ActionResult<Song>> Create(Song song, CancellationToken cancellationToken)
    {
        // ApiController valida Required y StringLength antes de ejecutar la acción.
        var created = await repository.CreateAsync(song, cancellationToken);
        return CreatedAtAction(nameof(ReadById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Song song, CancellationToken cancellationToken)
    {
        if (id != song.Id) return BadRequest("El ID de la URL debe coincidir con el cuerpo.");
        var updated = await repository.UpdateAsync(id, song, cancellationToken);
        if (!updated) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await repository.DeleteAsync(id, cancellationToken);
        if (!deleted) return NotFound();
        return NoContent();
    }
}