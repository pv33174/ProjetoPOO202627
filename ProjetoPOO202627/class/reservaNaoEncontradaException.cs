/// <summary>Lançada quando a reserva pedida não existe (404).</summary>
public class ReservaNaoEncontradaException : ReservaException
{
    public ReservaNaoEncontradaException(string mensagem) : base(mensagem)
    {
    }
}