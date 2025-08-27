using System.ComponentModel.DataAnnotations;

namespace ClienteApi.Service.Dtos.Input
{
    public class UpdateContatoInputDto
    {
        [Required]
        public string Tipo { get; set; } = string.Empty;
        [Required]
        public int Ddd { get; set; }
        [Required]
        public decimal Telefone { get; set; }
    }
}
