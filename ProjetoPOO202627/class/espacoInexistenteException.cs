/// <summary>Lançada quando o espaço pedido não existe (404).</summary>
public class EspacoInexistenteException : EspacoDesportivoException
{
    public EspacoInexistenteException(string mensagem) : base(mensagem)
    {
    }
}