using Microsoft.EntityFrameworkCore;
using SkryaginaFilms.DataAccess.Entities;
using SkryaginaFilms.Models;

namespace SkryaginaFilms.DataAccess
{
    public class SkryaginaFilmsDbContext : DbContext
    {
        public SkryaginaFilmsDbContext(DbContextOptions<SkryaginaFilmsDbContext> options) : base(options)
        {
        }
        public DbSet<FilmEntity> Films { get; set; }
        public DbSet<DirectorEntity> Directors { get; set; }
        public DbSet<FilmDirectorEntity> FilmDirectors { get; set; }
        public DbSet<FilmReviewEntity> Reviews { get; set; }
        public DbSet<UserEntity> Users { get; set; }
        public DbSet<WatchingListEntity> WatchingLists { get; set; }
        public DbSet<WatchingListFilmEntity> WatchingListFilms { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FilmDirectorEntity>().HasKey(k1 => new { k1.FilmId, k1.DirectorId });
            modelBuilder.Entity<WatchingListFilmEntity>().HasKey(k2 => new { k2.WatchingListId, k2.FilmId });
        }
    }
}