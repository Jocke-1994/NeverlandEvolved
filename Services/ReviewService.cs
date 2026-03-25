using AutoMapper;
using Microsoft.EntityFrameworkCore;
using NeverlandEvolved.Data;
using NeverlandEvolved.DTOs;
using NeverlandEvolved.Models;

namespace NeverlandEvolved.Services
{
    public class ReviewService : IReviewService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ReviewService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<IEnumerable<ReviewDto>> GetAllReviewsAsync()
        {
            var reviews = await _context.Reviews.ToListAsync();
            return _mapper.Map<IEnumerable<ReviewDto>>(reviews);

        }
        public async Task<ReviewDto?> GetReviewByIdAsync(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            return review == null ? null : _mapper.Map<ReviewDto>(review);

        }
        public async Task<ReviewDto> CreateReviewAsync(ReviewCreateDto reviewDto)
        {
            var review = _mapper.Map<Review>(reviewDto);
            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();
            return _mapper.Map<ReviewDto>(review);
        }
        public async Task<ReviewDto?> UpdateReviewAsync(int id, ReviewUpdateDto reviewDto)
        {
            var existingReview = await _context.Reviews.FindAsync(id);
            if (existingReview == null) return null;
            _mapper.Map(reviewDto, existingReview);
            await _context.SaveChangesAsync();
            return _mapper.Map<ReviewDto>(existingReview);
        }
        public async Task<bool> DeleteReviewAsync(int id)
        {
            var review = await _context.Reviews.FindAsync(id);
            if (review == null) return false;
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
