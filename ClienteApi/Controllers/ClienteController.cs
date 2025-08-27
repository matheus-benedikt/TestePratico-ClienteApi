using ClienteApi.Exceptions;
using ClienteApi.Service.Dtos.Input;
using ClienteApi.Service;
using Microsoft.AspNetCore.Mvc;
using ClienteApi.Service.Dtos.Output;
using ClienteApi.Domain.Entity;

namespace ClienteApi.Controllers
{
    [ApiController]
    [Route("cliente")]
    public class ClienteController : ControllerBase
    {
        private readonly ClienteService _service;

        public ClienteController(ClienteService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? nome, [FromQuery] string? email, [FromQuery] string? cpf)
        {
            try
            {
                return Ok(await _service.GetAllAsync(nome, email, cpf));
            }
            catch (BusinessException e)
            {
                return BadRequest(new { message = e.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, "Ocorreu um erro inesperado no servidor.");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                return Ok(await _service.GetByIdAsync(id));
            }
            catch (BusinessException e)
            {
                return NotFound(new { message = e.Message });
            }
        }

        [HttpPost("criar")]
        public async Task<IActionResult> Create([FromBody] CreateClienteInputDto input)
        {
            try
            {
                var result = await _service.CreateAsync(input);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (BusinessException e)
            {
                return BadRequest(new { message = e.Message });
            }
        }

        [HttpPut("atualizar/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateClienteInputDto input)
        {
            if (id != input.Id)
            {
                return BadRequest(new { message = "O ID da rota não corresponde ao ID do cliente." });
            }

            try
            {
                var clienteAtualizado = await _service.UpdateAsync(input);
                
                var resposta = new ApiResponseDto<ClienteOutputDto>("Cliente atualizado com sucesso!", clienteAtualizado);

                return Ok(resposta);
            }
            catch (BusinessException e)
            {
                return NotFound(new { message = e.Message });
            }
        }

        [HttpDelete("deletar/{id}")] 
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                return Ok(new ApiResponseDto<object>("Cliente removido com sucesso!"));
            }
            catch (BusinessException e)
            {
                return NotFound(new { message = e.Message });
            }
        }
        [HttpPut("{clienteId}/contato/{contatoId}")]
        public async Task<IActionResult> UpdateContato(int clienteId, int contatoId, [FromBody] UpdateContatoInputDto input)
        {
            try
            {
                var contato = await _service.UpdateContatoAsync(clienteId, contatoId, input);
                return Ok(new ApiResponseDto<ClienteOutputDto>("Contato atualizado com sucesso!", contato));
            }
            catch (BusinessException e)
            {
                return NotFound(new { message = e.Message });
            }
        }

        [HttpDelete("{clienteId}/contato/{contatoId}")]
        public async Task<IActionResult> DeleteContato(int clienteId, int contatoId)
        {
            try
            {
                await _service.DeleteContatoAsync(clienteId, contatoId);
                return Ok(new ApiResponseDto<object>("Contato removido com sucesso!"));
            }
            catch (BusinessException e) 
            { 
                return NotFound(new { message = e.Message }); 
            }
        }
        [HttpPut("{clienteId}/endereco/{enderecoId}")]
        public async Task<IActionResult> UpdateEndereco(int clienteId, int enderecoId, [FromBody] UpdateEnderecoInputDto input)
        {
            try 
            {
                var endereco = await _service.UpdateEnderecoAsync(clienteId, enderecoId, input);
                return Ok(new ApiResponseDto<ClienteOutputDto>("Endereço atualizado com sucesso!", endereco)); 
            }
            catch (BusinessException e) { return NotFound(new { message = e.Message }); }
        }

        [HttpDelete("{clienteId}/endereco/{enderecoId}")]
        public async Task<IActionResult> DeleteEndereco(int clienteId, int enderecoId)
        {
            try
            {
                await _service.DeleteEnderecoAsync(clienteId, enderecoId);
                return Ok(new ApiResponseDto<object>("Endereço removido com sucesso!"));
            }
            catch (BusinessException e) 
            { 
                return NotFound(new { message = e.Message }); 
            }
        }
    }
}
