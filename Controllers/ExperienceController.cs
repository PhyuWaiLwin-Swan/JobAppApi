using Microsoft.AspNetCore.Mvc;
using JobAppApi.Models;
using JobAppApi.Services;

namespace JobAppApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExperienceController : ControllerBase
    {
        private readonly IExperienceService _experienceService;
        private readonly ILogger<ExperienceController> _logger;

        public ExperienceController(IExperienceService experienceService, ILogger<ExperienceController> logger)
        {
            _experienceService = experienceService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetExperiences()
        {
            try
            {
                var experiences = await _experienceService.GetExperiencesAsync();
                _logger.LogInformation("Returning {Count} work experiences", experiences.Count);
                return Ok(experiences);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting work experiences");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetExperience(int id)
        {
            try
            {
                var experience = await _experienceService.GetExperienceAsync(id);
                if (experience == null)
                {
                    _logger.LogWarning("Experience with ID {Id} not found", id);
                    return NotFound();
                }
                
                return Ok(experience);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting experience with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddExperience(WorkExperience experience)
        {
            try
            {
                // For now, we'll just return the experience since we're reading from file
                // In a real application, you'd save to database
                return CreatedAtAction(nameof(GetExperience), new { id = experience.Id }, experience);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding work experience");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}