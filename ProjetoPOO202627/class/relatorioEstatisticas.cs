public class RelatorioEstatisticas
{
    private List<Reserva> ListaReservas = new List<Reserva>();
    private List<EspacoDesportivo> ListaEspacos = new List<EspacoDesportivo>();

    // --- Estatísticas ---

 public RelatorioEstatisticas(List<Reserva> reservas, List<EspacoDesportivo> espacos)
    {
        ListaReservas = reservas;
        ListaEspacos = espacos;
    }

    public int ObterTotalReservas()
    {
        return ListaReservas.Count;
    }

  // Conta quantas reservas tem um espaço
  public int ObterReservasPorEspaco(EspacoDesportivo espaco)
    {
        int contador = 0;

        foreach (Reserva r in ListaReservas)
        {
            if (r.Espaco == espaco)
            {
                contador++;
            }
        }

        return contador;
    }

 // Devolve as reservas que estão entre duas datas
    public List<Reserva> ObterReservasPorPeriodoTempo(TimeSpan horaInicio, TimeSpan horaFim)
    {
        List<Reserva> resultado = new List<Reserva>();

        foreach (Reserva r in ListaReservas)
        {
            if (r.HoraInicio >= horaInicio && r.HoraFim <= horaFim)
            {
                resultado.Add(r);
            }
        }

        return resultado;
    }

    // Devolve o espaço com mais reservas
    // Mostra os espaços ordenados do mais utilizado para o menos utilizado
    public void  ObterEspacoMaisUtilizado()
    {
        if (ListaEspacos.Count == 0)
        {
            Console.WriteLine("Não existem espaços registados.");
            return;
        }

        List<EspacoDesportivo> espacos = new List<EspacoDesportivo>();
        List<int> contagens = new List<int>();

        foreach (EspacoDesportivo e in ListaEspacos)
        {
            int contagem = ObterReservasPorEspaco(e);

            if (contagem > 0)
            {
                espacos.Add(e);
                contagens.Add(contagem);
            }
        }

        if (espacos.Count == 0)
        {
            Console.WriteLine("Ainda não existem espaços com reservas.");
            return;
        }

        // Bubble Sort decrescente (troca as duas listas em simultâneo)
        for (int i = 0; i < espacos.Count - 1; i++)
        {
            for (int j = 0; j < espacos.Count - 1 - i; j++)
            {
                if (contagens[j] < contagens[j + 1])
                {
                    int tempContagem = contagens[j];
                    contagens[j] = contagens[j + 1];
                    contagens[j + 1] = tempContagem;

                    EspacoDesportivo tempEspaco = espacos[j];
                    espacos[j] = espacos[j + 1];
                    espacos[j + 1] = tempEspaco;
                }
            }
        }

        Console.WriteLine("----- Espaços Mais Utilizados -----");

        for (int i = 0; i < espacos.Count; i++)
        {
            EspacoDesportivo e = espacos[i];

            Console.WriteLine((i + 1) + "º lugar - " + contagens[i] + " reserva(s)");
            Console.WriteLine("Id: " + e.IdEspaco);
            Console.WriteLine("Nome: " + e.NomeEspaco);
            Console.WriteLine("Tipo: " + e.TipoEspaco);
            Console.WriteLine("Localização: " + e.LocalizacaoEspaco);
            Console.WriteLine("Capacidade máxima: " + e.CapacidadeMax);
            Console.WriteLine("Estado: " + e.EstadoEspaco);
            Console.WriteLine("---------------------------------");
        }
    }

    public List<Reserva> ObterReservasPorPeriodoData(DateTime dataInicial, DateTime dataFinal)
    {
        List<Reserva> resultado = new List<Reserva>();

        foreach (Reserva r in ListaReservas)
        {
            if (r.Dia.Date >= dataInicial.Date && r.Dia.Date <= dataFinal.Date)
            {
                resultado.Add(r);
            }
        }

        return resultado;
    }



















// Horário de funcionamento dos espaços (ajusta se necessário)
    public TimeSpan HoraAbertura { get; set; } = new TimeSpan(8, 0, 0);
    public TimeSpan HoraFecho { get; set; } = new TimeSpan(22, 0, 0);

    public double ObterTaxaOcupacao(EspacoDesportivo espaco, DateTime inicio, DateTime fim, List<Reserva> Reservas)
    {
        // Horário de funcionamento (ajusta se necessário)
        int horaAbertura = 8;
        int horaFecho = 22;

        if (espaco == null)
        {
            Console.WriteLine("Erro: Espaço inválido.");
            return 0;
        }

        if (fim.Date < inicio.Date)
        {
            Console.WriteLine("Erro: A data de fim não pode ser anterior à data de início.");
            return 0;
        }

        // Nº de dias do período (inclui o dia de início e o dia de fim)
        int numeroDias = (fim.Date - inicio.Date).Days + 1;

        double horasPorDia = horaFecho - horaAbertura;
        double horasDisponiveis = numeroDias * horasPorDia;

        // Somar as horas das reservas deste espaço dentro do período
        double horasReservadas = 0;

        foreach (Reserva r in Reservas)
        {
            // Ignorar reservas de outros espaços
            if (r.Espaco == null || r.Espaco.IdEspaco != espaco.IdEspaco)
            {
                continue;
            }

            // Ignorar reservas fora do período
            if (r.Dia.Date < inicio.Date || r.Dia.Date > fim.Date)
            {
                continue;
            }

            // Ignorar reservas canceladas
            if (r.Estado != null && r.Estado.ToLower() == "cancelada")
            {
                continue;
            }

            horasReservadas += (r.HoraFim - r.HoraInicio).TotalHours;
        }

        double taxa = (horasReservadas / horasDisponiveis) * 100;

        // Segurança: nunca passar dos 100%
        if (taxa > 100)
        {
            taxa = 100;
        }

        return taxa;
    }


}
