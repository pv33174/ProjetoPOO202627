/// <summary>
/// Lançada quando um ficheiro de dados não existe, está corrompido ou não pode ser lido/escrito.
/// </summary>
public class FicheiroDadosException : SistemaException
{
    public FicheiroDadosException(string mensagem) : base(mensagem)
    {
    }

    public FicheiroDadosException(string mensagem, Exception causa) : base(mensagem, causa)
    {
    }
}