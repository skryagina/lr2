using SkryaginaFilms.DataAccess.Repositories;
using SkryaginaFilms.Models;
using SkryaginaFilms.Repositories;

namespace SkryaginaFilms.Application
{
    public class FilmReviewService(
        FilmReviewRepository reviewRepository,
        FilmRepository filmRepository,
        UserRepository userRepository)

    {
        public async Task<List<FilmReview>> GetAllReviews()
        {
            return await reviewRepository.GetReviews();
        }

        public async Task<List<FilmReview>> GetReviewsForFilm(Guid filmId)
        {
            var allReviews = await reviewRepository.GetReviews();
            return allReviews.Where(r => r.FilmId == filmId).ToList();
        }

        public async Task<List<FilmReview>> GetReviewsByUser(Guid userId)
        {
            var allReviews = await reviewRepository.GetReviews();
            return allReviews.Where(r => r.UserId == userId).ToList();
        }

        public async Task<Guid> CreateReview(FilmReview review)
        {
            var films = await filmRepository.GetFilm();
            var film = films.FirstOrDefault(b => b.Id == review.FilmId);
            if (film == null)
                throw new KeyNotFoundException($"Film with ID {review.FilmId} not found");

            var users = await userRepository.GetUsers();
            var user = users.FirstOrDefault(u => u.Id == review.UserId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {review.UserId} not found");

            var userReviews = await GetReviewsByUser(review.UserId);
            if (userReviews.Any(r => r.FilmId == review.FilmId))
                throw new InvalidOperationException("User has already reviewed this film");

            return await reviewRepository.CreateReview(review);
        }

        public async Task<FilmReview> UpdateReview(Guid reviewId, string reviewText, int rating)
        {
            var review = (await reviewRepository.GetReviews())
                .FirstOrDefault(r => r.Id == reviewId);

            if (review == null)
                throw new KeyNotFoundException($"Review with ID {reviewId} not found");

            var (updatedReview, error) = FilmReview.CreateFilmReview(
                review.FilmId,
                review.UserId,
                reviewText,
                rating,
                review.IsVerified
            );

            if (!string.IsNullOrEmpty(error))
                throw new ArgumentException(error);

            await reviewRepository.UpdateReview(reviewId, updatedReview.ReviewText, updatedReview.Rating);

            return updatedReview;
        }

        public async Task DeleteReview(Guid reviewId)
        {
            var allReviews = await reviewRepository.GetReviews();
            var existingReview = allReviews.FirstOrDefault(r => r.Id == reviewId);

            if (existingReview == null)
                throw new KeyNotFoundException($"Review with ID {reviewId} not found");

            await reviewRepository.DeleteReview(reviewId);
        }

        public async Task<double> GetAverageRatingForFilm(Guid filmId)
        {
            var reviews = await GetReviewsForFilm(filmId);

            if (!reviews.Any())
                return 0;

            return reviews.Average(r => r.Rating);
        }

        public async Task<int> GetReviewCountForFilm(Guid filmId)
        {
            var reviews = await GetReviewsForFilm(filmId);
            return reviews.Count;
        }

        public async Task<bool> HasUserReviewedFilm(Guid userId, Guid filmId)
        {
            var userReviews = await GetReviewsByUser(userId);
            return userReviews.Any(r => r.FilmId == filmId);
        }
    }
}
