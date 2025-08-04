namespace ImportacaoClientes.Application.DTOs
{
    public class ImportMessageDto
    {
        public string Bucket { get; set; } = default!;
        public string Key { get; set; } = default!;
    }
}
