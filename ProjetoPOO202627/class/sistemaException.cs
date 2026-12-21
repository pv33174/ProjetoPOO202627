using System;

/// <summary>
/// Base de todas as exceções do sistema. Permite apanhar qualquer erro nosso com um único catch.
/// </summary>
public class SistemaException : Exception
{
    public SistemaException(string mensagem) : base(mensagem)
    {
    }

    public SistemaException(string mensagem, Exception causa) : base(mensagem, causa)
    {
    }
}