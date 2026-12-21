/// <summary>Lançada quando o email ou a palavra-passe estão incorretos (401).</summary>
public class UtilizadorException : SistemaException
{
    public UtilizadorException(string mensagem) : base(mensagem)
    {
    }

    public UtilizadorException(string mensagem, Exception causa) : base(mensagem, causa)
    {
    }
}