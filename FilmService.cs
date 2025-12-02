using SkryaginaFilms.DataAccess.Repositories;
using SkryaginaFilms.Models;
using SkryaginaFilms.Repositories;

namespace SkryaginaFilms.Application
{
    public class FilmService(FilmRepository filmRepository)
    {
        public async Task<List<Film>> GetAllFilms()
        {
            return await filmRepository.GetFilm();
        }

        public async Task<Film?> GetFilmById(Guid id)
        {
            var films = await filmRepository.GetFilm();
            return films.FirstOrDefault(b => b.Id == id);
        }

        public async Task<List<Film>> GetFilmByDirector(string director)
        {
            return await filmRepository.GetFilmByDirector(director);
        }

        public async Task<Guid> CreateFilms(string title, string description, decimal price, List<string>? directorNames)
        {
            // Валидация для POST запроса
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required");

            if (price < 0)
                throw new ArgumentException("Price cannot be negative");

            if (directorNames == null || !directorNames.Any())
                throw new ArgumentException("A film must have at least one director");

            var directors = directorNames
                              .Select(a =>
                              {
                                  var (director, directorError) = Director.Create(Guid.NewGuid(), a);
                                  if (!string.IsNullOrEmpty(directorError))
                                      throw new ArgumentException($"Invalid director '{a}': {directorError}");
                                  return director;
                              })
                              .ToList();

            var (film, error) = Film.Create(Guid.NewGuid(), title, description, price, directors);
            if (!string.IsNullOrEmpty(error))
                throw new ArgumentException(error);

            return await filmRepository.CreateFilm(film);
        }

        public async Task<Guid> UpdateFilms(Guid id, string title, string description, List<Director>? directors, decimal price)
        {
            // Валидация для PUT запроса
            var existingFilm = await GetFilmById(id);
            if (existingFilm == null)
                throw new KeyNotFoundException($"Film with ID {id} not found");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required");

            if (price < 0)
                throw new ArgumentException("Price cannot be negative");

            if (directors == null || !directors.Any())
                throw new ArgumentException("A film must have at least one director");

            return await filmRepository.UpdateFilm(id, title, description, price, directors);
        }

        public async Task<Guid> DeleteFilms(Guid id)
        {
            var existingFilm = await GetFilmById(id);
            if (existingFilm == null)
                throw new KeyNotFoundException($"Film with ID {id} not found");

            await filmRepository.DeleteFilm(id);
            return id;
        }
    }
}