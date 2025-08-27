namespace ClienteApi.Domain.Entity
{
    public class Contato
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public int Ddd { get; set; }
        public decimal Telefone { get; set; }
    }
}
