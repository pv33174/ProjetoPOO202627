/// <summary>Lançada quando o equipamento pedido não existe (404).</summary>
public class EquipamentoInexistenteException : EquipamentoException
{
    public EquipamentoInexistenteException(string mensagem) : base(mensagem)
    {
    }
}