/// <summary>Lançada quando uma operação exige sessão iniciada e não há ninguém autenticado.</summary>
public class NaoAutenticadoException : Exception
{
    public NaoAutenticadoException(string mensagem) : base(mensagem)
    {
    }
}