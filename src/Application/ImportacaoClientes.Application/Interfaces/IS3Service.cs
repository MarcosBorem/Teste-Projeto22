using Microsoft.AspNetCore.Http;

namespace ImportacaoClientes.Application.Interfaces
{
    public interface IS3Service
    {
        Task<string> UploadFileAsync(IFormFile file, string bucketName);
    }
}
