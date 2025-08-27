namespace ClienteApi.Service.Dtos.Output
{
    public class ApiResponseDto<T>
    {
        public string Mensagem { get; set; }
        public T? Dados { get; set; }

        public ApiResponseDto(string mensagem, T? dados = default)
        {
            Mensagem = mensagem;
            Dados = dados;
        }
    }
}
