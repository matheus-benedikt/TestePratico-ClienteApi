using ClienteApi.Domain.Entity;
using ClienteApi.Domain.Repository;
using System.Text.Json;

namespace ClienteApi.Repository
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "clientes_db.json");

        private async Task<List<Cliente>> LerArquivoAsync()
        {
            if (!File.Exists(_filePath)) return new List<Cliente>();
            var json = await File.ReadAllTextAsync(_filePath);
            return string.IsNullOrEmpty(json)
                ? new List<Cliente>()
                : JsonSerializer.Deserialize<List<Cliente>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<Cliente>();
        }

        private async Task EscreverArquivoAsync(List<Cliente> clientes)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(clientes, options);
            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<Cliente> CreateAsync(Cliente cliente)
        {
            var clientes = await LerArquivoAsync();
            cliente.Id = clientes.Any() ? clientes.Max(c => c.Id) + 1 : 1;
            clientes.Add(cliente);
            await EscreverArquivoAsync(clientes);
            return cliente;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var clientes = await LerArquivoAsync();
            var cliente = clientes.FirstOrDefault(c => c.Id == id);
            if (cliente == null) return false;
            clientes.Remove(cliente);
            await EscreverArquivoAsync(clientes);
            return true;
        }

        public async Task<List<Cliente>> GetAllAsync(string? nome, string? email, string? cpf)
        {
            var clientes = await LerArquivoAsync();
            if (!string.IsNullOrWhiteSpace(nome))
                clientes = clientes.Where(c => c.Nome.Contains(nome, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!string.IsNullOrWhiteSpace(email))
                clientes = clientes.Where(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase)).ToList();
            if (!string.IsNullOrWhiteSpace(cpf))
                clientes = clientes.Where(c => c.Cpf == cpf).ToList();
            return clientes;
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            var clientes = await LerArquivoAsync();
            return clientes.FirstOrDefault(c => c.Id == id);
        }

        public async Task<Cliente> UpdateAsync(Cliente clienteAtualizado)
        {
            var clientes = await LerArquivoAsync();
            var index = clientes.FindIndex(c => c.Id == clienteAtualizado.Id);
            if (index == -1) throw new KeyNotFoundException("Cliente não encontrado.");
            clientes[index] = clienteAtualizado;
            await EscreverArquivoAsync(clientes);
            return clienteAtualizado;
        }

        public async Task<bool> CpfJaExisteAsync(string cpf, int idExcecao = 0)
        {
            var clientes = await LerArquivoAsync();
            return clientes.Any(c => c.Cpf == cpf && c.Id != idExcecao);
        }

        public async Task<bool> EmailJaExisteAsync(string email, int idExcecao = 0)
        {
            var clientes = await LerArquivoAsync();
            return clientes.Any(c => c.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && c.Id != idExcecao);
        }
    }
}
