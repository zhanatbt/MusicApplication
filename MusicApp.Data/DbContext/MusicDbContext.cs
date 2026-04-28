using System.Data.Entity;
using MusicApp.Data.Models;

namespace MusicApp.Data.Context
{
    public class MusicDbContext : DbContext
    {
        public MusicDbContext(string connectionString) : base(connectionString) { }
        public MusicDbContext() : base("name=MusicAppDB") { }

        public DbSet<User> Users { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Album> Albums { get; set; }
        public DbSet<Track> Tracks { get; set; }
        public DbSet<Playlist> Playlists { get; set; }
        public DbSet<PlaylistTrack> PlaylistTracks { get; set; }
        public DbSet<TrackArtist> TrackArtists { get; set; }
        public DbSet<Recommendation> Recommendations { get; set; }
        public DbSet<PasswordResetRequest> PasswordResetRequests { get; set; } // ← новое

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // PlaylistTrack
            modelBuilder.Entity<PlaylistTrack>()
                .HasKey(pt => new { pt.PlaylistId, pt.TrackId });
            modelBuilder.Entity<PlaylistTrack>()
                .HasRequired(pt => pt.Playlist)
                .WithMany(p => p.PlaylistTracks)
                .HasForeignKey(pt => pt.PlaylistId);
            modelBuilder.Entity<PlaylistTrack>()
                .HasRequired(pt => pt.Track)
                .WithMany(t => t.PlaylistTracks)
                .HasForeignKey(pt => pt.TrackId);

            // TrackArtist
            modelBuilder.Entity<TrackArtist>()
                .HasKey(ta => new { ta.TrackId, ta.ArtistId });
            modelBuilder.Entity<TrackArtist>()
                .HasRequired(ta => ta.Track)
                .WithMany(t => t.TrackArtists)
                .HasForeignKey(ta => ta.TrackId);
            modelBuilder.Entity<TrackArtist>()
                .HasRequired(ta => ta.Artist)
                .WithMany(a => a.TrackArtists)
                .HasForeignKey(ta => ta.ArtistId);

            // PasswordResetRequest
            modelBuilder.Entity<PasswordResetRequest>()
                .HasRequired(r => r.User)
                .WithMany(u => u.PasswordResetRequests)
                .HasForeignKey(r => r.UserId);

            // Уникальный логин
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username).IsUnique();

            // Длины строк
            modelBuilder.Entity<User>()
                .Property(u => u.Username).HasMaxLength(100);
            modelBuilder.Entity<User>()
                .Property(u => u.Role).HasMaxLength(20);
            modelBuilder.Entity<Track>()
                .Property(t => t.Title).HasMaxLength(200);
            modelBuilder.Entity<Artist>()
                .Property(a => a.Name).HasMaxLength(200);
            modelBuilder.Entity<Album>()
                .Property(a => a.Title).HasMaxLength(200);
            modelBuilder.Entity<Genre>()
                .Property(g => g.Name).HasMaxLength(100);
        }
    }
}