using Amazon.S3;
using Amazon.S3.Model;
using ImportacaoClientes.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace ImportacaoClientes.Infrastructure.S3
{
    internal class S3Service : IS3Service
    {
        private readonly AmazonS3Client _client;
        private readonly IConfiguration _configuration;
        private readonly string _bucketName;

        public S3Service(AmazonS3Client client, IConfiguration configuration)
        {
            _client = client;
            _configuration = configuration;
            _bucketName = _configuration["AWS:BucketName"]
                          ?? throw new ArgumentNullException("Bucket name not configured.");
        }

        public async Task<string> UploadFileAsync(IFormFile file, string bucketName)
        {
            var filename = $"{Guid.NewGuid()}_{file.FileName}";

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            stream.Position = 0;

            var request = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = filename,
                InputStream = stream
            };

            var response = await _client.PutObjectAsync(request);

            if (response.HttpStatusCode != System.Net.HttpStatusCode.OK)
                throw new Exception($"Erro ao enviar para o S3: {response.HttpStatusCode}");

            return filename;
        }
    }
}
