using Microsoft.Azure.CognitiveServices.Vision.ComputerVision;
using Microsoft.Azure.CognitiveServices.Vision.ComputerVision.Models;

namespace BullEMVP.Services
{
    public class VisionService
    {
        private readonly ComputerVisionClient _client;

        public VisionService(IConfiguration configuration)
        {
            var endpoint = configuration["ComputerVision:Endpoint"];
            var key = configuration["ComputerVisionKey"];
            _client = new ComputerVisionClient(new ApiKeyServiceClientCredentials(key))
            {
                Endpoint = endpoint
            };
        }

        public async Task<int> AnalyzeFoodLevelAsync(string imageUrl)
        {
            var features = new List<VisualFeatureTypes?>
            {
                VisualFeatureTypes.Description,
                VisualFeatureTypes.Tags
            };

            var result = await _client.AnalyzeImageAsync(imageUrl, features);
            var tags = result.Tags.Select(t => t.Name.ToLower()).ToList();

            // Lógica simple para determinar nivel de comedero (1-5)
            if (tags.Contains("empty")) return 1;
            if (tags.Contains("low")) return 2;
            if (tags.Contains("half")) return 3;
            if (tags.Contains("mostly full")) return 4;
            if (tags.Contains("full")) return 5;
            return 3; // default: medio
        }
    }
}