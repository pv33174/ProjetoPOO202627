using System;

public class UtilizadorInexistenteException : Exception
{
    public UtilizadorInexistenteException(int id)
        : base("Não existe nenhum utilizador com o Id " + id + ".")
    {
    }
}