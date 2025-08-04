using ImportacaoClientes.Application.DTOs;

namespace ImportacaoClientes.Application.Interfaces
{
    public interface IRabbitMqProducer
    {
        Task PublicarMensagemAsync(ImportMessageDto mensagem);
    }
}
