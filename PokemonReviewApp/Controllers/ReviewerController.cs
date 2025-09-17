using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PokemonReviewApp.DTOs;
using PokemonReviewApp.Interfaces;

namespace PokemonReviewApp.Controllers
{
    [Route("api/reviewer")]
    [ApiController]
    public class ReviewerController : ControllerBase
    {
        private readonly IReviewerRepository _reviewerRepository;
        private readonly IMapper _mapper;
        public ReviewerController(IReviewerRepository reviewerRepository, IMapper mapper)
        {
            _reviewerRepository = reviewerRepository;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> GetReviewers()
        {
            var reviewers = await _reviewerRepository.GetReviewersAsync();
            return Ok(_mapper.Map<ICollection<ReviewerDto>>(reviewers));
        }
        [HttpGet("{reviewerId}")]
        public async Task<IActionResult> GetReviewer(int reviewerId)
        {
            if (!await _reviewerRepository.ReviewerExists(reviewerId))
                return NotFound();
            var reviewer = await _reviewerRepository.GetReviewerAsync(reviewerId);
            return Ok(_mapper.Map<ReviewerDto>(reviewer));
        }
        [HttpGet("{reviewerId}/reviews")]
        public async Task<IActionResult> GetReviewsByReviewer(int reviewerId)
        {
            if (!await _reviewerRepository.ReviewerExists(reviewerId))
                return NotFound();
            var reviews = await _reviewerRepository.GetReviewsByReviewerAsync(reviewerId);
            return Ok(_mapper.Map<ICollection<ReviewDto>>(reviews));
        }

        [HttpPost]
        public async Task<IActionResult> CreateReviewer([FromBody] ReviewerDto reviewerCreate)
        {
            if (reviewerCreate == null)
                return BadRequest(ModelState);
            var reviewer = _mapper.Map<Models.Reviewer>(reviewerCreate);
            var createdReviewer = await _reviewerRepository.CreateAsync(reviewer);
            return Ok(_mapper.Map<ReviewerDto>(createdReviewer));
        }
        [HttpPut("{reviewerId}")]
        public async Task<IActionResult> UpdateReviewer(int reviewerId, [FromBody] ReviewerDto reviewerUpdate)
        {
            if (reviewerUpdate == null)
                return BadRequest(ModelState);
            if (!await _reviewerRepository.ReviewerExists(reviewerId))
                return NotFound();
            var updatedReviewer = await _reviewerRepository.UpdateAsync(reviewerId, _mapper.Map<Models.Reviewer>(reviewerUpdate));
            return Ok(_mapper.Map<ReviewerDto>(updatedReviewer));
        }
        [HttpDelete("{reviewerId}")]
        public async Task<IActionResult> DeleteReviewer(int reviewerId)
        {
            if (!await _reviewerRepository.ReviewerExists(reviewerId))
                return NotFound();
            var deletedReviewer = await _reviewerRepository.DeleteAsync(reviewerId);
            return Ok(_mapper.Map<ReviewerDto>(deletedReviewer));
        }
    }
}
