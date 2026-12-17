using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Data;

public class SongDbContext(DbContextOptions<SongDbContext> options) : DbContext(options)
{
    public DbSet<Song> Songs => Set<Song>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Mapear la entidad a la tabla existente creada con el script del laboratorio.
        var song = modelBuilder.Entity<Song>();
        song.ToTable("TBL_SONG", "dbo");
        song.HasKey(s => s.Id);
        song.Property(s => s.Id).HasColumnName("ID_SONG").ValueGeneratedOnAdd();
        song.Property(s => s.Name).HasColumnName("SONG_NAME").HasMaxLength(50).IsUnicode(false).IsRequired();
        song.Property(s => s.Path).HasColumnName("SONG_PATH").HasMaxLength(255).IsUnicode(false).IsRequired();
        song.Property(s => s.Plays).HasColumnName("PLAYS");
    }
}