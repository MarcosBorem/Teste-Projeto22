using ImportacaoClientes.Application.DTOs;
using ImportacaoClientes.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ImportacaoClientes.Api.Controllers
{
    [ApiController]
    [Route("clientes")]
    public class ClientsController : ControllerBase
    {
        private readonly IS3Service _s3Service;
        private readonly IRabbitMqProducer _producer;

        public ClientsController(IS3Service s3Service, IRabbitMqProducer producer)
        {
            _s3Service = s3Service;
            _producer = producer;
        }

        [HttpPost("importar")]
        public async Task<IActionResult> ImportarClientes(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Arquivo inválido.");

            string bucketName = "import-clientes";

            string key = await _s3Service.UploadFileAsync(file, bucketName);

            var message = new ImportMessageDto
            {
                Bucket = bucketName,
                Key = key
            };

            await _producer.PublicarMensagemAsync(message);

            return Accepted(new { mensagem = "Arquivo recebido e enviado para processamento." });
        }
    }
}
