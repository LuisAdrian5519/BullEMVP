using Azure.Storage.Blobs;

namespace BullEMVP.Services
{
    public class BlobService
    {
        private readonly BlobContainerClient _containerClient;

        public BlobService(IConfiguration configuration)
        {
            var connectionString = configuration["BlobStorage"];
            Console.WriteLine($"BlobStorage connection: {connectionString?.Substring(0, 20) ?? "NULL"}");
            _containerClient = new BlobContainerClient(connectionString, "fotos");
        }

        public async Task<string> UploadImageAsync(IFormFile file)
        {
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var blobClient = _containerClient.GetBlobClient(fileName);

            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, overwrite: true);

            return blobClient.Uri.ToString();
        }
    }
}