using ClienteApi.Domain.Entity;
using ClienteApi.Service.Dtos.Input;
using ClienteApi.Service.Dtos.Output;
using AutoMapper;

namespace ClienteApi
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateClienteInputDto, Cliente>();
            CreateMap<UpdateClienteInputDto, Cliente>();
            CreateMap<ContatoInputDto, Contato>();
            CreateMap<EnderecoInputDto, Endereco>();

            CreateMap<Cliente, ClienteOutputDto>();
            CreateMap<Contato, ContatoOutputDto>()
                .ForMember(dest => dest.TelefoneCompleto, opt => opt.MapFrom(src => $"({src.Ddd}) {src.Telefone}"));
            CreateMap<Endereco, EnderecoOutputDto>();
            CreateMap<UpdateContatoInputDto, Contato>();
            CreateMap<UpdateEnderecoInputDto, Endereco>();
            CreateMap<Cliente, ClienteOutputDto>();
        }
    }
}
