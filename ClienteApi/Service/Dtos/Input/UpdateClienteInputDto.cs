using System.ComponentModel.DataAnnotations;

namespace ClienteApi.Service.Dtos.Input
{
    public class UpdateClienteInputDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public string Nome { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Cpf { get; set; } = string.Empty;
        [Required]
        public string Rg { get; set; } = string.Empty;
        public List<ContatoInputDto> Contatos { get; set; } = new();
        public List<EnderecoInputDto> Enderecos { get; set; } = new();
    }
}
