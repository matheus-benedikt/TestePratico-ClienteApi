using AutoMapper;
using ClienteApi.Domain.Entity;
using ClienteApi.Domain.Repository;
using ClienteApi.Exceptions;
using ClienteApi.Service.Dtos.Input;
using ClienteApi.Service.Dtos.Output;

namespace ClienteApi.Service
{
    public class ClienteService
    {
        private readonly IClienteRepository _repository;
        private readonly IMapper _mapper;

        public ClienteService(IClienteRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<ClienteOutputDto>> GetAllAsync(string? nome, string? email, string? cpf)
        {
            var clientes = await _repository.GetAllAsync(nome, email, cpf);
            return _mapper.Map<List<ClienteOutputDto>>(clientes);
        }

        public async Task<ClienteOutputDto> GetByIdAsync(int id)
        {
            var cliente = await _repository.GetByIdAsync(id);
            if (cliente == null)
            {
                throw new BusinessException("Cliente não encontrado.");
            }
            return _mapper.Map<ClienteOutputDto>(cliente);
        }

        public async Task<ClienteOutputDto> CreateAsync(CreateClienteInputDto input)
        {
            if (await _repository.CpfJaExisteAsync(input.Cpf))
                throw new BusinessException("Já existe um cliente com este CPF.");
            if (await _repository.EmailJaExisteAsync(input.Email))
                throw new BusinessException("Já existe um cliente com este E-mail.");

            var cliente = _mapper.Map<Cliente>(input);

            int proximoContatoId = 1;
            cliente.Contatos.ForEach(c => c.Id = proximoContatoId++);

            int proximoEnderecoId = 1;
            cliente.Enderecos.ForEach(e => e.Id = proximoEnderecoId++);

            var novoCliente = await _repository.CreateAsync(cliente);
            return _mapper.Map<ClienteOutputDto>(novoCliente);
        }
        public async Task<ClienteOutputDto> UpdateAsync(UpdateClienteInputDto input)
        {
            var clienteExistente = await _repository.GetByIdAsync(input.Id);
            if (clienteExistente == null)
            {
                throw new BusinessException("Cliente não encontrado para atualização.");
            }

            if (await _repository.CpfJaExisteAsync(input.Cpf, input.Id))
                throw new BusinessException("Já existe outro cliente com este CPF.");
            if (await _repository.EmailJaExisteAsync(input.Email, input.Id))
                throw new BusinessException("Já existe outro cliente com este E-mail.");

            _mapper.Map(input, clienteExistente);

            int proximoContatoId = clienteExistente.Contatos.Any() ? clienteExistente.Contatos.Max(c => c.Id) + 1 : 1;
            foreach (var contato in clienteExistente.Contatos.Where(c => c.Id == 0))
            {
                contato.Id = proximoContatoId++;
            }

            int proximoEnderecoId = clienteExistente.Enderecos.Any() ? clienteExistente.Enderecos.Max(e => e.Id) + 1 : 1;
            foreach (var endereco in clienteExistente.Enderecos.Where(e => e.Id == 0))
            {
                endereco.Id = proximoEnderecoId++;
            }

            var clienteAtualizado = await _repository.UpdateAsync(clienteExistente);
            return _mapper.Map<ClienteOutputDto>(clienteAtualizado);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var clienteExistente = await _repository.GetByIdAsync(id);
            if (clienteExistente == null)
            {
                throw new BusinessException("Cliente não encontrado para exclusão.");
            }

            return await _repository.DeleteAsync(id);
        }

        public async Task<ClienteOutputDto> UpdateContatoAsync(int clienteId, int contatoId, UpdateContatoInputDto input)
        {
            var cliente = await _repository.GetByIdAsync(clienteId) ?? throw new BusinessException("Cliente não encontrado.");
            var contato = cliente.Contatos.FirstOrDefault(c => c.Id == contatoId) ?? throw new BusinessException("Contato não encontrado para este cliente.");

            _mapper.Map(input, contato);

            await _repository.UpdateAsync(cliente);
            return _mapper.Map<ClienteOutputDto>(cliente);
        }

        public async Task<bool> DeleteContatoAsync(int clienteId, int contatoId)
        {
            var cliente = await _repository.GetByIdAsync(clienteId) ?? throw new BusinessException("Cliente não encontrado.");
            var contato = cliente.Contatos.FirstOrDefault(c => c.Id == contatoId) ?? throw new BusinessException("Contato não encontrado para este cliente.");

            cliente.Contatos.Remove(contato);
            await _repository.UpdateAsync(cliente);
            return true;
        }

        public async Task<ClienteOutputDto> UpdateEnderecoAsync(int clienteId, int enderecoId, UpdateEnderecoInputDto input)
        {
            var cliente = await _repository.GetByIdAsync(clienteId) ?? throw new BusinessException("Cliente não encontrado.");
            var endereco = cliente.Enderecos.FirstOrDefault(e => e.Id == enderecoId) ?? throw new BusinessException("Endereço não encontrado para este cliente.");

            _mapper.Map(input, endereco);

            await _repository.UpdateAsync(cliente);
            return _mapper.Map<ClienteOutputDto>(cliente);
        }

        public async Task<bool> DeleteEnderecoAsync(int clienteId, int enderecoId)
        {
            var cliente = await _repository.GetByIdAsync(clienteId) ?? throw new BusinessException("Cliente não encontrado.");
            var endereco = cliente.Enderecos.FirstOrDefault(e => e.Id == enderecoId) ?? throw new BusinessException("Endereço não encontrado para este cliente.");

            cliente.Enderecos.Remove(endereco);
            await _repository.UpdateAsync(cliente);
            return true;
        }
    }
}
