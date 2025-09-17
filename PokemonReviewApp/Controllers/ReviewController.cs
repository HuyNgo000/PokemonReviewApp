using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PokemonReviewApp.DTOs;
using PokemonReviewApp.Interfaces;

namespace PokemonReviewApp.Controllers
{
    [Route("api/review")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IMapper _mapper;
        public ReviewController(IReviewRepository reviewRepository, IMapper mapper)
        {
            _reviewRepository = reviewRepository;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetReviews()
        {
            var reviews = await _reviewRepository.GetAllAsync();
            if(!ModelState.IsValid) 
                return BadRequest(ModelState);
            return Ok(_mapper.Map<ICollection<ReviewDto>>(reviews));
        }
        [HttpGet("{reviewId}")]
        public async Task<IActionResult> GetReview(int reviewId)
        {
            if (!await _reviewRepository.ReviewExistsAsync(reviewId))
                return NotFound();
            var review = await _reviewRepository.GetByIdAsync(reviewId);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            return Ok(_mapper.Map<ReviewDto>(review));
        }
        [HttpGet("{reviewId}/pokemon")]
        public async Task<IActionResult> GetPokemonByReview(int reviewId)
        {
            if (!await _reviewRepository.ReviewExistsAsync(reviewId))
                return NotFound();
            var pokemon = await _reviewRepository.GetPokemonByReviewIdAsync(reviewId);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            return Ok(_mapper.Map<PokemonDto>(pokemon));
        }
        [HttpGet("{reviewId}/reviewer")]
        public async Task<IActionResult> GetReviewerByReview(int reviewId)
        {
            if (!await _reviewRepository.ReviewExistsAsync(reviewId))
                return NotFound();
            var reviewer = await _reviewRepository.GetReviewerByReviewIdAsync(reviewId);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            return Ok(_mapper.Map<ReviewerDto>(reviewer));
        }
        [HttpGet("pokemon/{pokeId}")]
        public async Task<IActionResult> GetReviewsByPokemon(int pokeId)
        {
            var reviews = await _reviewRepository.GetReviewsByPokemonIdAsync(pokeId);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            return Ok(_mapper.Map<ICollection<ReviewDto>>(reviews));
        }
        [HttpGet("reviewer/{reviewerId}")]
        public async Task<IActionResult> GetReviewsByReviewer(int reviewerId)
        {
            var reviews = await _reviewRepository.GetReviewsByReviewerIdAsync(reviewerId);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            return Ok(_mapper.Map<ICollection<ReviewDto>>(reviews));
        }

        [HttpPost]
        public async Task<IActionResult> CreateReview([FromQuery] int pokeId, [FromQuery] int reviewerId, [FromBody] ReviewDto reviewCreate)
        {
            if (reviewCreate == null)
                return BadRequest(ModelState);
            var review = _mapper.Map<Models.Review>(reviewCreate);
            var createdReview = await _reviewRepository.CreateAsync(pokeId, reviewerId, review);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            return Ok(_mapper.Map<ReviewDto>(createdReview));
        }

        [HttpPut("{reviewId}")]
        public async Task<IActionResult> UpdateReview(int reviewId, [FromBody] ReviewDto reviewUpdate)
        {
            if (reviewUpdate == null)
                return BadRequest(ModelState);
            if (!await _reviewRepository.ReviewExistsAsync(reviewId))
                return NotFound();
            var updatedReview = await _reviewRepository.UpdateAsync(reviewId, reviewUpdate);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            return Ok(_mapper.Map<ReviewDto>(updatedReview));
        }

        [HttpDelete("{reviewId}")]
        public async Task<IActionResult> DeleteReview(int reviewId)
        {
            if (!await _reviewRepository.ReviewExistsAsync(reviewId))
                return NotFound();
            var deletedReview = await _reviewRepository.DeleteAsync(reviewId);
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            return Ok(_mapper.Map<ReviewDto>(deletedReview));
        }
    }
}
