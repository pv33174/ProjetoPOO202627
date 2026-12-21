/// <summary>Lançada quando o utilizador está autenticado mas não tem permissão (ex.: cliente a usar funções de administrador).</summary>
public class AcessoNegadoException : SistemaException
{
    public AcessoNegadoException(string mensagem) : base(mensagem)
    {
    }

    public AcessoNegadoException(string mensagem, Exception causa) : base(mensagem, causa)
    {
    }
}