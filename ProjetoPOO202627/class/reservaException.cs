/// <summary>Lançada quando ocorre um erro relacionado a reservas.</summary>
public class ReservaException : SistemaException
{
    public ReservaException(string mensagem) : base(mensagem)
    {
    }

    public ReservaException(string mensagem, Exception causa) : base(mensagem, causa)
    {
    }
}