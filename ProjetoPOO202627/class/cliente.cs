/// <summary>
/// Representa um utilizador do tipo cliente, que pode consultar as suas reservas.
/// </summary>
public class Cliente : Utilizador
{
    /// <summary>
    /// Cria um novo cliente, reutilizando o construtor da classe base <see cref="Utilizador"/>.
    /// </summary>
    /// <summary>
    /// Cria um novo cliente, reutilizando o construtor da classe base <see cref="Utilizador"/>.
    /// </summary>
    /// <param name="id">Identificador único do cliente.</param>
    /// <param name="nomeUtilizador">Nome de utilizador.</param>
    /// <param name="email">Endereço de email do cliente.</param>
    /// <param name="palavraPasse">Palavra-passe da conta.</param>
    /// <param name="tipoDeUtilizador">Tipo de utilizador atribuído à conta.</param>
    //tem q ir buscar o construtor da classe mãe, que é a classe Utilizador, para poder criar um cliente com os mesmos atributos de um utilizador
    public Cliente(int id, string nomeUtilizador, string email, string palavraPasse, string tipoDeUtilizador)
    : base(id, nomeUtilizador, email, palavraPasse, tipoDeUtilizador)
    {
    }

    /// <summary>
    /// Mostra na consola todas as reservas deste cliente.
    /// Se não existir nenhuma, apresenta a mensagem "Não tem reservas.".
    /// </summary>
    /// <param name="sistema">Sistema que contém a lista de reservas a consultar.</param>
    public void MostrarReservas(Sistema sistema)
    {
        bool encontrou = false;

        foreach (Reserva r in sistema.Reservas)
        {
            if (r.Cliente.Id == Id)
            {
                Console.WriteLine("Reserva nº " + r.Id);
                Console.WriteLine("Espaço: " + r.Espaco.NomeEspaco + " (" + r.Espaco.TipoEspaco + ")");
                Console.WriteLine("Local: " + r.Espaco.LocalizacaoEspaco);
                Console.WriteLine("Dia: " + r.Dia.ToString("dd/MM/yyyy"));
                Console.WriteLine("Horário: " + r.HoraInicio.ToString(@"hh\:mm") + " - " + r.HoraFim.ToString(@"hh\:mm"));
                Console.WriteLine("Estado: " + r.Estado);
                Console.WriteLine("-----------------------------");
                encontrou = true;
            }
        }

        if (!encontrou)
        {
            Console.WriteLine("Não tem reservas.");
        }
    }
}