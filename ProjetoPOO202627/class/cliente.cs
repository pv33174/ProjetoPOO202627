public class Cliente : Utilizador
{
    //tem q ir buscar o construtor da classe mãe, que é a classe Utilizador, para poder criar um cliente com os mesmos atributos de um utilizador
    public Cliente(int id, string nomeUtilizador, string email, string palavraPasse, string tipoDeUtilizador)
    : base(id, nomeUtilizador, email, palavraPasse, tipoDeUtilizador)
    {
    }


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