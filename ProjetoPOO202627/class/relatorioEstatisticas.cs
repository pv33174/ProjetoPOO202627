/// <summary>
/// Gera estatísticas sobre as reservas e a utilização dos espaços desportivos.
/// </summary>
public class RelatorioEstatisticas
{
    /// <summary>
    /// Reservas analisadas pelo relatório.
    /// </summary>
    private List<Reserva> ListaReservas = new List<Reserva>();

    /// <summary>
    /// Espaços desportivos analisados pelo relatório.
    /// </summary>
    private List<EspacoDesportivo> ListaEspacos = new List<EspacoDesportivo>();

    // --- Estatísticas ---

    /// <summary>
    /// Cria um novo relatório de estatísticas.
    /// </summary>
    /// <param name="reservas">Lista de reservas a analisar.</param>
    /// <param name="espacos">Lista de espaços desportivos a analisar.</param>
    public RelatorioEstatisticas(List<Reserva> reservas, List<EspacoDesportivo> espacos)
        {
            ListaReservas = reservas;
            ListaEspacos = espacos;
        }

        /// <summary>
        /// Obtém o número total de reservas, em qualquer estado.
        /// </summary>
        /// <returns>O total de reservas.</returns>
        public int ObterTotalReservas()
        {
            return ListaReservas.Count;
        }


    /// <summary>
    /// Conta as reservas de um espaço, em qualquer estado.
    /// </summary>
    /// <remarks>
    /// A comparação é feita pela referência do objeto e não pelo Id.
    /// </remarks>
    /// <param name="espaco">Espaço a consultar.</param>
    /// <returns>O número de reservas do espaço.</returns>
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

    /// <summary>
    /// Obtém as reservas que começam e terminam dentro de um intervalo de horas,
    /// independentemente do dia.
    /// </summary>
    /// <param name="horaInicio">Hora de início do intervalo (inclusive).</param>
    /// <param name="horaFim">Hora de fim do intervalo (inclusive).</param>
    /// <returns>A lista de reservas contidas no intervalo.</returns>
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

    /// <summary>
    /// Mostra na consola os espaços com reservas, ordenados do mais para o menos utilizado.
    /// </summary>
    /// <remarks>
    /// Os espaços sem reservas não são apresentados. A ordenação usa Bubble Sort.
    /// </remarks>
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


    /// <summary>
    /// Obtém as reservas cujo dia está dentro de um período de datas.
    /// </summary>
    /// <param name="dataInicial">Data de início do período (inclusive).</param>
    /// <param name="dataFinal">Data de fim do período (inclusive).</param>
    /// <returns>A lista de reservas do período.</returns>
    public List<Reserva> ObterReservasPorPeriodoData(DateTime dataInicial, DateTime dataFinal)
    {
        if (dataFinal.Date < dataInicial.Date)
        {
            throw new DadosInvalidosException("A data de fim não pode ser anterior à data de início.");
        }
        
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






















    /// <summary>
    /// Hora de abertura dos espaços. Por omissão, 08:00.
    /// </summary>
    // Horário de funcionamento dos espaços (ajusta se necessário)
    public TimeSpan HoraAbertura { get; set; } = new TimeSpan(8, 0, 0);

    /// <summary>
    /// Hora de fecho dos espaços. Por omissão, 22:00.
    /// </summary>
    public TimeSpan HoraFecho { get; set; } = new TimeSpan(22, 0, 0);

    /// <summary>
    /// Indica se uma reserva conta para a taxa de ocupação.
    /// Só contam as reservas confirmadas ou concluídas.
    /// </summary>
    /// <param name="r">Reserva a avaliar.</param>
    /// <returns>true se a reserva contar; caso contrário, false.</returns>
    /// <exception cref="DadosInvalidosException">Se a data final for anterior à data inicial.</exception>
    public bool ContaParaOcupacao(Reserva r)  // Auxiliar: só Confirmada e Concluida contam para a ocupação
    {
        if (r.Estado == null)
        {
            return false;
        }

        string estado = r.Estado.ToLower();

        return estado == "confirmada" || estado == "concluida" || estado == "concluída";
    }


    /// <summary>
   /// Calcula a taxa de ocupação de um espaço num período.
   /// </summary>
   /// <remarks>
   /// Considera um horário fixo das 08h às 22h (14 horas por dia).
   /// O resultado é limitado a 100%.
   /// </remarks>
   /// <param name="espaco">Espaço a analisar.</param>
   /// <param name="inicio">Data de início do período (inclusive).</param>
   /// <param name="fim">Data de fim do período (inclusive).</param>
   /// <param name="Reservas">Reservas a considerar no cálculo.</param>
   /// <returns>A taxa de ocupação, em percentagem.</returns>
   /// <exception cref="DadosInvalidosException">Se o espaço for nulo ou se a data final for anterior à data inicial.</exception>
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

    /// <summary>
    /// Calcula a taxa de ocupação de todos os espaços indicados num período.
    /// </summary>
    /// <param name="inicio">Data de início do período (inclusive).</param>
    /// <param name="fim">Data de fim do período (inclusive).</param>
    /// <param name="espacos">Espaços a analisar.</param>
    /// <param name="reservas">Reservas a considerar no cálculo.</param>
    /// <returns>Uma lista com a taxa de ocupação de cada espaço.</returns>
    /// <exception cref="DadosInvalidosException">Se a data final for anterior à data inicial.</exception>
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


    /// <summary>
    /// Mostra na consola uma tabela com a taxa de ocupação de cada espaço,
    /// acompanhada de uma barra (um "#" por cada 5%).
    /// </summary>
    /// <param name="inicio">Data de início do período (inclusive).</param>
    /// <param name="fim">Data de fim do período (inclusive).</param>
    /// <param name="espacos">Espaços a apresentar.</param>
    /// <param name="reservas">Reservas a considerar no cálculo.</param>
    /// <exception cref="DadosInvalidosException">Se a data final for anterior à data inicial.</exception>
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
















    /// <summary>
    /// Indica se uma reserva está confirmada ou concluída.
    /// </summary>
    /// <param name="r">Reserva a avaliar.</param>
    /// <returns>true se a reserva contar; caso contrário, false.</returns>
  // Só contam as reservas Confirmadas e Concluídas
    private bool ReservaConta(Reserva r)
    {
        if (string.IsNullOrWhiteSpace(r.Estado))
            return false;

        string estado = r.Estado.ToLower();
        return estado == "confirmada" || estado == "concluida" || estado == "concluída";
    }

    /// <summary>
    /// Conta as reservas confirmadas ou concluídas de um espaço, comparando pelo Id.
    /// </summary>
    /// <param name="espaco">Espaço a consultar.</param>
    /// <returns>O número de reservas válidas.</returns>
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
    // <summary>
    /// Obtém o ranking de todos os espaços, do mais para o menos utilizado,
    /// com base nas reservas confirmadas e concluídas.
    /// </summary>
    /// <returns>A lista ordenada, com a posição de cada espaço.</returns>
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

    /// <summary>
    /// Representa uma linha do ranking de utilização dos espaços.
    /// </summary>

 // Linha do ranking
    public class EspacoRanking
    {
        /// <summary>
        /// Posição no ranking (começa em 1).
        /// </summary>
        public int Posicao { get; set; }

        /// <summary>
        /// Identificador do espaço.
        /// </summary>
        public int IdEspaco { get; set; }

        /// <summary>
        /// Nome do espaço.
        /// </summary>
        public string Nome { get; set; } = "";

        /// <summary>
        /// Tipo do espaço.
        /// </summary>
        public string Tipo { get; set; } = "";

        /// <summary>
        /// Localização do espaço.
        /// </summary>
        public string Localizacao { get; set; } = "";

        /// <summary>
        /// Número de reservas válidas do espaço.
        /// </summary>
        public int TotalReservas { get; set; }
    }


/// <summary>
/// Guarda a taxa de ocupação de um espaço.
/// </summary>
 // Guarda o resultado de cada espaço
public class OcupacaoEspaco
{
    /// <summary>
    /// Identificador do espaço.
    /// </summary>
    public int IdEspaco { get; set; }

    /// <summary>
    /// Nome do espaço.
    /// </summary>
    public string NomeEspaco { get; set; }

    /// <summary>
    /// Taxa de ocupação, em percentagem.
    /// </summary>
    public double Taxa { get; set; }


    /// <summary>
    /// Cria um novo resultado de ocupação.
    /// </summary>
    /// <param name="id">Identificador do espaço.</param>
    /// <param name="nome">Nome do espaço.</param>
    /// <param name="taxa">Taxa de ocupação, em percentagem.</param>
    public OcupacaoEspaco(int id, string nome, double taxa)
    {
        IdEspaco = id;
        NomeEspaco = nome;
        Taxa = taxa;
    }
}