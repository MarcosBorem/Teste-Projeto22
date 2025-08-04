using ImportacaoClientes.Domain.Entities;
using ImportacaoClientes.Domain.Interfaces;
using ImportacaoClientes.Infrastructure.Persistence;

namespace ImportacaoClientes.Infrastructure.Repositories
{
    internal class ClienteRepository : IClienteRepository
    {
        private readonly AppDbContext _context;

        public ClienteRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task SalvarClientesAsync(IEnumerable<Cliente> clientes)
        {
            await _context.Clientes.AddRangeAsync(clientes);
            await _context.SaveChangesAsync();
        }
    }
}
