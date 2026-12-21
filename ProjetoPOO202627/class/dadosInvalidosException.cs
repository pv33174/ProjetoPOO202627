/// <summary>
/// Lançada quando os dados recebidos são inválidos
/// (ex.: datas incoerentes, espaço nulo num relatório).
/// </summary>
public class DadosInvalidosException : SistemaException
{
    public DadosInvalidosException(string mensagem) : base(mensagem)
    {
    }

    public DadosInvalidosException(string mensagem, Exception causa) : base(mensagem, causa)
    {
    }
}