namespace ClienteApi.Service.Dtos.Output
{
    public class ClienteOutputDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public List<ContatoOutputDto> Contatos { get; set; } = new();
        public List<EnderecoOutputDto> Enderecos { get; set; } = new();
    }
    public class ContatoOutputDto
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string TelefoneCompleto { get; set; } = string.Empty;
    }
    public class EnderecoOutputDto
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Logradouro { get; set; } = string.Empty;
        public int Numero { get; set; }
        public string Bairro { get; set; } = string.Empty;
        public string? Complemento { get; set; }
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
    }
}
