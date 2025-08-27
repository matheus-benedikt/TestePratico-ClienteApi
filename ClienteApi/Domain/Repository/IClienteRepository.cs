using ClienteApi.Domain.Entity;

namespace ClienteApi.Domain.Repository
{
    public interface IClienteRepository
    {
        Task<List<Cliente>> GetAllAsync(string? nome, string? email, string? cpf);
        Task<Cliente?> GetByIdAsync(int id);
        Task<Cliente> CreateAsync(Cliente cliente);
        Task<Cliente> UpdateAsync(Cliente cliente);
        Task<bool> DeleteAsync(int id);
        Task<bool> CpfJaExisteAsync(string cpf, int idExcecao = 0);
        Task<bool> EmailJaExisteAsync(string email, int idExcecao = 0);
    }
}
