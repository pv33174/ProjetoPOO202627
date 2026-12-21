/// <summary>Lançada quando ocorre um erro relacionado a equipamentos.</summary>
public class EquipamentoException : SistemaException
{
    public EquipamentoException(string mensagem) : base(mensagem)
    {
    }

    public EquipamentoException(string mensagem, Exception causa) : base(mensagem, causa)
    {
    }
}