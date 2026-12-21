/// <summary>Lançada quando o email ou a palavra-passe estão incorretos.</summary>
public class LoginInvalidoException : Exception
{
    public LoginInvalidoException(string mensagem) : base(mensagem)
    {
    }
}