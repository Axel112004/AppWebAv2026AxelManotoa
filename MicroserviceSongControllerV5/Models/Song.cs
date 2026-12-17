using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.Models;

public class Song
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string Path { get; set; } = string.Empty;

    public int? Plays { get; set; }
}