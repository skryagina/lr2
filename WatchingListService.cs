using SkryaginaFilms.DataAccess.Repositories;
using SkryaginaFilms.Models;
using SkryaginaFilms.Repositories;

namespace SkryaginaFilms.Application
{
    public class WatchingListService(WatchingListRepository watchingListRepository, FilmRepository filmRepository, UserRepository userRepository)
    {
        public async Task<List<WatchingList>> GetAllWatchingLists()
        {
            return await watchingListRepository.GetWatchingLists();
        }

        public async Task<WatchingList?> GetWatchingListById(Guid id)
        {
            return await watchingListRepository.GetWatchingListById(id);
        }

        public async Task<List<WatchingList>> GetWatchingListsByUser(Guid userId)
        {
            var allLists = await watchingListRepository.GetWatchingLists();
            return allLists.Where(rl => rl.UserId == userId).ToList();
        }

        public async Task<Guid> CreateWatchingList(WatchingList watchingList)
        {
            var users = await userRepository.GetUsers();
            var user = users.FirstOrDefault(u => u.Id == watchingList.UserId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {watchingList.UserId} not found");

            return await watchingListRepository.CreateWatchingList(watchingList);

        }

        public async Task<Guid> UpdateWatchingList(Guid id, string name, string description, bool isPublic)
        {
            var existingList = await watchingListRepository.GetWatchingListById(id);
            if (existingList == null)
                throw new KeyNotFoundException($"Watching list with ID {id} not found");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Watching list name is required");

            return await watchingListRepository.UpdateWatchingList(id, name, description, isPublic);
        }

        public async Task DeleteWatchingList(Guid id)
        {
            var existingList = await watchingListRepository.GetWatchingListById(id);
            if (existingList == null)
                throw new KeyNotFoundException($"Watching list with ID {id} not found");

            await watchingListRepository.DeleteWatchingList(id);
        }

        public async Task<WatchingList> AddFilmToWatchingList(Guid watchingListId, Guid filmId)
        {
            var watchingList = await watchingListRepository.GetWatchingListById(watchingListId);
            if (watchingList == null)
                throw new KeyNotFoundException($"Watching list with ID {watchingListId} not found");

            var films = await filmRepository.GetFilm();
            var film = films.FirstOrDefault(b => b.Id == filmId);
            if (film == null)
                throw new KeyNotFoundException($"Film with ID {filmId} not found");

            if (await watchingListRepository.IsFilmInWatchingList(watchingListId, filmId))
                throw new InvalidOperationException("Film is already in the watching list");

            await watchingListRepository.AddFilmToWatchingList(watchingListId, filmId);

            var updatedList = await watchingListRepository.GetWatchingListById(watchingListId);
            return updatedList!;
        }

        public async Task<WatchingList> RemoveFilmFromWatchingList(Guid watchingListId, Guid filmId)
        {
            var watchingList = await watchingListRepository.GetWatchingListById(watchingListId);
            if (watchingList == null)
                throw new KeyNotFoundException($"Watching list with ID {watchingListId} not found");

            if (!await watchingListRepository.IsFilmInWatchingList(watchingListId, filmId))
                throw new InvalidOperationException("Film is not in the watching list");

            await watchingListRepository.RemoveFilmFromWatchingList(watchingListId, filmId);

            var updatedList = await watchingListRepository.GetWatchingListById(watchingListId);
            return updatedList!;
        }

        public async Task<List<Film>> GetFilmsInWatchingList(Guid watchingListId)
        {
            var watchingList = await watchingListRepository.GetWatchingListById(watchingListId);
            if (watchingList == null)
                throw new KeyNotFoundException($"Watching list with ID {watchingListId} not found");

            var allFilms = await filmRepository.GetFilm();
            var filmIds = watchingList.FilmIds;

            return allFilms.Where(b => filmIds.Contains(b.Id)).ToList();
        }

        public async Task<bool> IsFilmInWatchingList(Guid watchingListId, Guid filmId)
        {
            return await watchingListRepository.IsFilmInWatchingList(watchingListId, filmId);
        }

        public async Task<int> GetWatchingListFilmCount(Guid watchingListId)
        {
            var watchingList = await watchingListRepository.GetWatchingListById(watchingListId);
            return watchingList?.FilmIds.Count ?? 0;
        }
    }
}
