using Microsoft.AspNetCore.Mvc;
using NeverlandEvolved.DTOs;
using NeverlandEvolved.Services;

namespace NeverlandEvolved.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews()
        {
            try
            {
                return Ok(await _reviewService.GetAllReviewsAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ett fel uppstod när recensionerna skulle hämtas: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewDto>> GetReview(int id)
        {
            try
            {
                var review = await _reviewService.GetReviewByIdAsync(id);
                if (review == null) return NotFound();
                return Ok(review);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ett fel uppstod när recensionen skulle hämtas: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<ActionResult<ReviewDto>> PostReview(ReviewCreateDto reviewDto)
        {
            try
            {
                var createdReview = await _reviewService.CreateReviewAsync(reviewDto);
                return CreatedAtAction(nameof(GetReview), new { id = createdReview.Id }, createdReview);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ett fel uppstod när recensionen skulle skapas: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutReview(int id, ReviewUpdateDto reviewDto)
        {
            try
            {
                var updatedReview = await _reviewService.UpdateReviewAsync(id, reviewDto);
                if (updatedReview == null) return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ett fel uppstod när recensionen skulle uppdateras: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            try
            {
                var success = await _reviewService.DeleteReviewAsync(id);
                if (!success) return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Ett fel uppstod när recensionen skulle raderas: {ex.Message}");
            }
        }
    }
}