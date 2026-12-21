/// <summary>Lançada quando já existe uma reserva para o mesmo espaço e horário (409).</summary>
public class ConflitoHorarioException : ReservaException
{
    public ConflitoHorarioException(string mensagem) : base(mensagem)
    {
    }
}