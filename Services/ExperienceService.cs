using System.Text.Json;
using JobAppApi.Models;

namespace JobAppApi.Services
{
    public interface IExperienceService
    {
        Task<List<WorkExperience>> GetExperiencesAsync();
        Task<WorkExperience?> GetExperienceAsync(int id);
    }

    public class ExperienceService : IExperienceService
    {
        private readonly IWebHostEnvironment _environment;
        private List<WorkExperience>? _experiences;
        private readonly ILogger<ExperienceService> _logger;

        public ExperienceService(IWebHostEnvironment environment, ILogger<ExperienceService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<List<WorkExperience>> GetExperiencesAsync()
        {
            if (_experiences != null)
                return _experiences;

            try
            {
                var filePath = Path.Combine(_environment.ContentRootPath, "Data", "workExperiences.json");
                
                if (!File.Exists(filePath))
                {
                    _logger.LogWarning("JSON file not found at: {FilePath}", filePath);
                    return new List<WorkExperience>();
                }

                var json = await File.ReadAllTextAsync(filePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                _experiences = JsonSerializer.Deserialize<List<WorkExperience>>(json, options);
                _logger.LogInformation("Loaded {Count} work experiences from JSON file", _experiences?.Count ?? 0);

                return _experiences ?? new List<WorkExperience>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading work experiences from JSON file");
                return new List<WorkExperience>();
            }
        }

        public async Task<WorkExperience?> GetExperienceAsync(int id)
        {
            var experiences = await GetExperiencesAsync();
            return experiences.FirstOrDefault(e => e.Id == id);
        }
    }
}