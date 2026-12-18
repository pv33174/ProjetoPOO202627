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


    public bool ContaParaOcupacao(Reserva r)  // Auxiliar: só Confirmada e Concluida contam para a ocupação
    {
        if (r.Estado == null)
        {
            return false;
        }

        string estado = r.Estado.ToLower();

        return estado == "confirmada" || estado == "concluida" || estado == "concluída";
    }


   public double ObterTaxaOcupacao(EspacoDesportivo espaco, DateTime inicio, DateTime fim, List<Reserva> Reservas)
    {
        if (espaco == null)
        {
            throw new DadosInvalidosException("Espaço inválido.");
        }

        if (fim.Date < inicio.Date)
        {
            throw new DadosInvalidosException("A data de fim não pode ser anterior à data de início.");
        }


        // Nº de dias do período (inclui o dia de início e o dia de fim)
        int numeroDias = (fim.Date - inicio.Date).Days + 1;

        // Horário de funcionamento: 08h às 22h
        int horaAbertura = 8;
        int horaFecho = 22;

        double horasPorDia = horaFecho - horaAbertura;          // 14
        double horasDisponiveis = numeroDias * horasPorDia;     // 14 x nº de dias
        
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

            // Só contam Confirmadas e Concluídas
            if (!ContaParaOcupacao(r))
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

     //Versão para TODOS os espaços (devolve a lista de resultados)
    public List<OcupacaoEspaco> ObterTaxaOcupacaoTodos(DateTime inicio, DateTime fim,List<EspacoDesportivo>espacos,List<Reserva> reservas)
    {
        if (fim.Date < inicio.Date)
        {
            throw new DadosInvalidosException("A data de fim não pode ser anterior à data de início.");
        }

        List<OcupacaoEspaco> resultado = new List<OcupacaoEspaco>();

        foreach (EspacoDesportivo e in espacos)
        {
            double taxa = ObterTaxaOcupacao(e, inicio, fim, reservas);
            resultado.Add(new OcupacaoEspaco(e.IdEspaco, e.NomeEspaco, taxa));
        }

        return resultado;
    }

    //Tabela com a % por espaço (com barra)
    public void MostrarTaxaOcupacaoTodos(DateTime inicio, DateTime fim, List<EspacoDesportivo> espacos, List<Reserva> reservas)
    {
        List<OcupacaoEspaco> lista = ObterTaxaOcupacaoTodos(inicio, fim, espacos, reservas);

        if (lista.Count == 0)
        {
            Console.WriteLine("Não existem espaços registados.");
            return;
        }

        Console.WriteLine("----- Taxa de Ocupação (" + inicio.ToString("dd/MM/yyyy") + " a " + fim.ToString("dd/MM/yyyy") + ") -----");

        Console.WriteLine("Id | Espaço                | Ocupação");
        Console.WriteLine("---------------------------------------------------------");

        foreach (OcupacaoEspaco o in lista)
        {
                // Barra: 1 "#" por cada 5%
                int tamanhoBarra = (int)(o.Taxa / 5);
                string barra = new string('#', tamanhoBarra);

                Console.WriteLine(o.IdEspaco.ToString().PadRight(2) + " | " +
                                o.NomeEspaco.PadRight(21) + " | " +
                                o.Taxa.ToString("F1").PadLeft(5) + "% " + barra);
        }
    }

















  // Só contam as reservas Confirmadas e Concluídas
    private bool ReservaConta(Reserva r)
    {
        if (string.IsNullOrWhiteSpace(r.Estado))
            return false;

        string estado = r.Estado.ToLower();
        return estado == "confirmada" || estado == "concluida" || estado == "concluída";
    }

    // Conta as reservas válidas de um espaço
    public int ObterReservasValidasPorEspaco(EspacoDesportivo espaco)
    {
        int contador = 0;

        foreach (Reserva r in ListaReservas)
        {
            if (r.Espaco != null && r.Espaco.IdEspaco == espaco.IdEspaco && ReservaConta(r))
            {
                contador++;
            }
        }

        return contador;
    }

    // 7.1 Todos os espaços, do mais utilizado para o menos utilizado
    public List<EspacoRanking> ObterEspacosMaisUtilizados()
    {
        List<EspacoRanking> ranking = new List<EspacoRanking>();

        foreach (EspacoDesportivo e in ListaEspacos)
        {
            EspacoRanking linha = new EspacoRanking();
            linha.IdEspaco = e.IdEspaco;
            linha.Nome = e.NomeEspaco;
            linha.Tipo = e.TipoEspaco;
            linha.Localizacao = e.LocalizacaoEspaco;
            linha.TotalReservas = ObterReservasValidasPorEspaco(e);
            ranking.Add(linha);
        }

        // Bubble Sort decrescente por TotalReservas
        for (int i = 0; i < ranking.Count - 1; i++)
        {
            for (int j = 0; j < ranking.Count - 1 - i; j++)
            {
                if (ranking[j].TotalReservas < ranking[j + 1].TotalReservas)
                {
                    EspacoRanking temp = ranking[j];
                    ranking[j] = ranking[j + 1];
                    ranking[j + 1] = temp;
                }
            }
        }

        // Numerar as posições depois de ordenar
        for (int i = 0; i < ranking.Count; i++)
        {
            ranking[i].Posicao = i + 1;
        }

        return ranking;
    }
   







}

 // Linha do ranking
    public class EspacoRanking
    {
        public int Posicao { get; set; }
        public int IdEspaco { get; set; }
        public string Nome { get; set; } = "";
        public string Tipo { get; set; } = "";
        public string Localizacao { get; set; } = "";
        public int TotalReservas { get; set; }
    }














 // Guarda o resultado de cada espaço
public class OcupacaoEspaco
{
    public int IdEspaco { get; set; }
    public string NomeEspaco { get; set; }
    public double Taxa { get; set; }

    public OcupacaoEspaco(int id, string nome, double taxa)
    {
        IdEspaco = id;
        NomeEspaco = nome;
        Taxa = taxa;
    }
}

// Exceção (se ainda não existir noutro ficheiro)
public class DadosInvalidosException : Exception
{
    public DadosInvalidosException(string mensagem) : base(mensagem)
    {
    }
}

   



