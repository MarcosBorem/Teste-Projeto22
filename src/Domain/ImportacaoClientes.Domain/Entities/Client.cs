namespace ImportacaoClientes.Domain.Entities
{
    public class Cliente
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = default!;
        public string CPF { get; set; } = default!;
        public string Email { get; set; } = default!;
    }
}
