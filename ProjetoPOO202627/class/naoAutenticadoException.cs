/// <summary>Lançada quando uma operação exige sessão iniciada e não há ninguém autenticado.</summary>
public class NaoAutenticadoException : SistemaException
{
    public NaoAutenticadoException(string mensagem) : base(mensagem)
    {
    }

    public NaoAutenticadoException(string mensagem, Exception causa) : base(mensagem, causa)
    {
    }
}