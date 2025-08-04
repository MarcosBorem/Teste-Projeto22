using ImportacaoClientes.Domain.Entities;

namespace ImportacaoClientes.Domain.Interfaces
{
    public interface IClienteRepository
    {
        Task SalvarClientesAsync(IEnumerable<Cliente> clientes);
    }
}
