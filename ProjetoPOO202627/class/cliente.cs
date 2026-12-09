public class Cliente : Utilizador
{
    //tem q ir buscar o construtor da classe mãe, que é a classe Utilizador, para poder criar um cliente com os mesmos atributos de um utilizador
    public Cliente(int id, string nomeUtilizador, string email, string palavraPasse, string tipoDeUtilizador)
    : base(id, nomeUtilizador, email, palavraPasse, tipoDeUtilizador)
    {
    }


    public void MostrarReservas(Sistema nossoSistema)
    {
        bool encontrou = false;

        foreach (Reserva r in nossoSistema.Reservas)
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


    public Reserva CriarReserva(Sistema nossoSistema, EspacoDesportivo espaco, DateTime dia,
                            TimeSpan horaInicio, TimeSpan horaFim)
    {
        return nossoSistema.CriarReserva(this, espaco, dia, horaInicio, horaFim);
    }

    public void MostrarEspacos(Sistema nossoSistema)
    {
        nossoSistema.MostrarEspacos();
    }

    public void PesquisarEspacos(Sistema nossoSistema, string tipo, string localizacao,
                                string estado, int capacidadeMinima)
    {
        nossoSistema.PesquisarEspacos(tipo, localizacao, estado, capacidadeMinima);
    }

    public bool CancelarReserva(Sistema sistema, int idReserva)
    {
        return sistema.CancelarReserva(this, idReserva);
    }

    public bool AlterarReserva(Sistema sistema, int idReserva, DateTime novoDia,
                           TimeSpan novaHoraInicio, TimeSpan novaHoraFim)
    {
        return sistema.AlterarReserva(this, idReserva, novoDia, novaHoraInicio, novaHoraFim);
    }



    /*

    // Criar uma nova reserva
    public void CriarReserva(Sistema sistema, EspacoDesportivo espaco,
                             DateTime dia, TimeSpan horaInicio,
                             TimeSpan horaFim)
    {
        Reserva novaReserva = new Reserva(
            sistema.AtribuirIdReserva(),
            this,
            espaco,
            dia,
            horaInicio,
            horaFim,
            "Pendente"
        );

        sistema.GuardarReserva(novaReserva);
    }

    // Cancelar uma reserva
    public void CancelarReserva(Sistema sistema, int idReserva)
    {
        foreach (Reserva r in sistema.Reservas)
        {
            if (r.Id == idReserva && r.Cliente.Id == Id)
            {
                r.CancelarReserva();
                return;
            }
        }
    }

    // Alterar reserva
    
    
    */

    

   
}