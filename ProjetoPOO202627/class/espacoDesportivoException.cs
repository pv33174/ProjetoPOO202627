/// <summary>Lançada quando ocorre um erro relacionado a espaços desportivos.</summary>
public class EspacoDesportivoException : SistemaException
{
    public EspacoDesportivoException(string mensagem) : base(mensagem)
    {
    }

    public EspacoDesportivoException(string mensagem, Exception causa) : base(mensagem, causa)
    {
    }
}