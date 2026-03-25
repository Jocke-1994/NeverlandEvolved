using NeverlandEvolved.DTOs;

namespace NeverlandEvolved.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewDto>> GetAllReviewsAsync();
        Task<ReviewDto?> GetReviewByIdAsync(int id);
        Task<ReviewDto> CreateReviewAsync(ReviewCreateDto review);
        Task<ReviewDto?> UpdateReviewAsync(int id, ReviewUpdateDto review);
        Task<bool> DeleteReviewAsync(int id);
    }
}
