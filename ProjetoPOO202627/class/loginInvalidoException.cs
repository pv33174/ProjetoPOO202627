/// <summary>Lançada quando o email ou a palavra-passe estão incorretos (401).</summary>
public class LoginInvalidoException : SistemaException
{
    public LoginInvalidoException(string mensagem) : base(mensagem)
    {
    }

    public LoginInvalidoException(string mensagem, Exception causa) : base(mensagem, causa)
    {
    }
}