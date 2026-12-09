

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
    public EspacoDesportivo? ObterEspacoMaisUtilizado()
    {
        EspacoDesportivo? maisUtilizado = null;
        int maiorContagem = -1;

        foreach (EspacoDesportivo e in ListaEspacos)
        {
            int contagem = ObterReservasPorEspaco(e);

            if (contagem > maiorContagem)
            {
                maiorContagem = contagem;
                maisUtilizado = e;
            }
        }

        return maisUtilizado;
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

    public void MostrarPainelRelatorios( )
        {
        
            string opcao = "";
            while(opcao != "0")
            {
                Console.WriteLine();
                Console.WriteLine("===== PAINEL DE RELATÓRIOS =====");
                Console.WriteLine("1 - Número total de reservas");
                Console.WriteLine("2 - Reservas por espaço");
                Console.WriteLine("3 - Reservas por período temporal");
                Console.WriteLine("4 - Espaços mais utilizados");
                Console.WriteLine("0 - Voltar");
                Console.Write("Opção: ");
                opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                    Console.WriteLine("Total de reservas: " + ObterTotalReservas());
                    break;

                    case "2":
                        foreach (EspacoDesportivo e in ListaEspacos)
                        {
                            Console.WriteLine(e.NomeEspaco + ": " + ObterReservasPorEspaco(e) + " reservas");
                        }
                    break;

                    case "3":
                        Console.Write("Data inicial (dd/mm/aaaa): ");
                        DateTime dataInicial;
                        if (!DateTime.TryParse(Console.ReadLine(), out dataInicial))
                        {
                            Console.WriteLine("Data inicial inválida.");
                            break;
                        }

                        Console.Write("Data final (dd/mm/aaaa): ");
                        DateTime dataFinal;
                        if (!DateTime.TryParse(Console.ReadLine(), out dataFinal))
                        {
                            Console.WriteLine("Data final inválida.");
                            break;
                        }

                        if (dataFinal < dataInicial)
                        {
                            Console.WriteLine("A data final não pode ser anterior à data inicial.");
                            break;
                        }
                        
                        List<Reserva> reservasPeriodo = ObterReservasPorPeriodoData (dataInicial, dataFinal);
                    Console.WriteLine("Reservas no período: " + reservasPeriodo.Count);

                    foreach (Reserva r in reservasPeriodo)
                    {
                        Console.WriteLine("- " + r.Dia.ToString("dd/MM/yyyy") + " | " + r.Espaco.NomeEspaco);
                    }

                        
                        break;

                    case "4":
                        EspacoDesportivo? maisUtilizado = ObterEspacoMaisUtilizado();

                        if (maisUtilizado == null)
                        {
                            Console.WriteLine("Não existem espaços registados.");
                        }
                        else
                        {
                            Console.WriteLine("Espaço mais utilizado: " + maisUtilizado.NomeEspaco
                                + " (" + ObterReservasPorEspaco(maisUtilizado) + " reservas)");
                        }
                        break;

                    case "0":
                        Console.WriteLine("A voltar...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;

                        
                }
            }
            
        }



}
