


/// <summary>
/// Define as rotas da API relacionadas com a gestão de reservas de espaços desportivos.
/// </summary>

public static class ReservasRotas
{


    /// <summary>
    /// Converte um objeto <see cref="Reserva"/> para um objeto anónimo simples (sem palavra-passe) adequado para resposta em JSON.
    /// </summary>
    /// 
    /// <param name="r">A reserva a converter.</param>
    /// <returns>Um objeto anónimo com os principais dados da reserva.</returns>

    // Converte a reserva para um objeto simples (sem palavra-passe)
    public static object ReservaParaJson(Reserva r)
    {
        return new
        {
            id = r.Id,
            nomeCliente = r.Cliente.NomeUtilizador,
            idEspaco = r.Espaco.IdEspaco,
            nomeEspaco = r.Espaco.NomeEspaco,
            dia = r.Dia.ToString("yyyy-MM-dd"),
            horaInicio = r.HoraInicio.ToString(@"hh\:mm"),
            horaFim = r.HoraFim.ToString(@"hh\:mm"),
            estado = r.Estado
        };
    }


    /// <summary>
    /// Converte uma lista de reservas numa lista de objetos simples para resposta em JSON.
    /// </summary>
    /// 
    /// <param name="reservas">Lista de reservas a converter.</param>
    /// 
    /// <returns>Uma lista de objetos anónimos representando as reservas.</returns>

    // Converte uma lista de reservas numa lista de objetos simples
    private static List<object> ListaReservasParaJson(List<Reserva> reservas)
    {
        List<object> resultado = new List<object>();
        foreach (Reserva r in reservas)
        {
            resultado.Add(ReservaParaJson(r));
        }
        return resultado;
    }


    /// <summary>
    /// Tenta ler e converter o dia e as horas de um pedido de reserva.
    /// </summary>
    /// 
    /// <param name="d">Objeto com os dados da nova reserva enviados pelo cliente.</param>
    /// <param name="dia">Data da reserva convertida, caso seja válida.</param>
    /// <param name="inicio">Hora de início convertida, caso seja válida.</param>
    /// <param name="fim">Hora de fim convertida, caso seja válida.</param>
    /// 
    /// <returns><c>true</c> se todos os valores forem válidos e convertidos com sucesso; caso contrário, <c>false</c>.</returns>

    // Lê o dia e as horas enviados pela página (devolve false se algo vier inválido)
    private static bool TentarLerPedido(NovaReserva d, out DateTime dia, out TimeSpan inicio, out TimeSpan fim)
    {
        dia = DateTime.MinValue;
        inicio = TimeSpan.Zero;
        fim = TimeSpan.Zero;

        if (d == null || string.IsNullOrEmpty(d.Dia) || string.IsNullOrEmpty(d.HoraInicio) || string.IsNullOrEmpty(d.HoraFim))
            return false;

        try
        {
            dia = Convert.ToDateTime(d.Dia);
            inicio = ConverterHora(d.HoraInicio);
            fim = ConverterHora(d.HoraFim);
        }
        catch (FormatException)
        {
            return false;
        }
        catch (OverflowException)
        {
            return false;
        }

        return true;
    }


    /// <summary>
    /// Converte uma string de hora no formato "HH:mm" (ou "HH:mm:ss") para um <see cref="TimeSpan"/>.
    /// </summary>
    /// 
    /// <param name="hora">Texto que representa a hora.</param>
    /// 
    /// <returns>O valor correspondente em <see cref="TimeSpan"/>.</returns>

    private static TimeSpan ConverterHora(string hora)
    {
        string[] partes = hora.Split(':');

        if (partes.Length < 2 || partes.Length > 3)
            throw new FormatException("A hora tem de ter o formato HH:mm.");

        int horas = Convert.ToInt32(partes[0]);
        int minutos = Convert.ToInt32(partes[1]);

        if (horas < 0 || horas > 23 || minutos < 0 || minutos > 59)
            throw new FormatException("Hora fora do intervalo.");

        return new TimeSpan(horas, minutos, 0);
    }

    /// <summary>
    /// Mapeia todos os endpoints HTTP para operações sobre reservas (listar, consultar, criar, confirmar, cancelar e alterar).
    /// </summary>
    /// 
    /// <param name="app">Aplicação web onde as rotas serão registadas.</param>
    /// <param name="sistema">Instância do sistema que contém os dados e a lógica de negócio.</param>

    public static void MapReservas(this WebApplication app, Sistema sistema)
    {
        // VER TODAS AS RESERVAS (só admin), com filtro opcional por período
        app.MapGet("/reservas", (DateTime? inicio, DateTime? fim) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver todas as reservas." }, statusCode: 403);

            sistema.AtualizarEstadosReservas();

            // Sem parâmetros: devolve todas
            if (inicio == null && fim == null)
                return Results.Json(ListaReservasParaJson(sistema.Reservas));

            List<Reserva> filtradas = new List<Reserva>();
            foreach (Reserva r in sistema.Reservas)
            {
                // junta o dia com a hora para comparar datas completas
                DateTime inicioReserva = r.Dia.Date + r.HoraInicio;
                DateTime fimReserva = r.Dia.Date + r.HoraFim;

                // a reserva tem de ficar toda dentro do período
                if (inicio != null && inicioReserva < inicio.Value) continue;
                if (fim != null && fimReserva > fim.Value) continue;

                filtradas.Add(r);
            }

            return Results.Json(ListaReservasParaJson(filtradas));
        });

        // VER AS RESERVAS DE UM CLIENTE
        app.MapGet("/utilizadores/{id:int}/reservas", (int id) =>
        {
            Utilizador u = sistema.UtilizadorAutenticado;
            if (u == null)
                throw new NaoAutenticadoException("Tem de iniciar sessão.");

            if (u is Cliente && u.Id != id)
                return Results.Json(new { erro = "Só pode ver as suas reservas." }, statusCode: 403);


            sistema.AtualizarEstadosReservas();

            Cliente cliente = null;
            foreach (Utilizador x in sistema.Utilizadores)
            {
                if (x.Id == id)
                {
                    cliente = x as Cliente;
                    break;
                }
            }

            if (cliente == null)
                return Results.Json(new { erro = "Cliente não encontrado." }, statusCode: 404);

            return Results.Json(ListaReservasParaJson(sistema.ObterReservasDoUtilizador(cliente)));
        });

        // CRIAR RESERVA (só cliente)
        app.MapPost("/reservas", (NovaReserva d) =>
        {
            if (!sistema.EstaAutenticado())
                throw new NaoAutenticadoException("Tem de iniciar sessão para reservar.");

            Cliente cliente = sistema.UtilizadorAutenticado as Cliente;
            if (cliente == null)
                return Results.Json(new { erro = "Só clientes podem reservar." }, statusCode: 403);

            if (!TentarLerPedido(d, out DateTime dia, out TimeSpan horaInicio, out TimeSpan horaFim))
                return Results.Json(new { erro = "Dia ou hora inválidos." }, statusCode: 400);

            EspacoDesportivo espaco = null;
            foreach (EspacoDesportivo e in sistema.Espacos)
            {
                if (e.IdEspaco == d.IdEspaco)
                {
                    espaco = e;
                    break;
                }
            }

            if (espaco == null)
                throw new EspacoInexistenteException("Espaço não encontrado.");

            Reserva criada = sistema.CriarReserva(cliente, espaco, dia, horaInicio, horaFim);
            return Results.Json(ReservaParaJson(criada));
        });

        // CONFIRMAR RESERVA (só admin)
        app.MapPut("/reservas/{id:int}/confirmar", (int id) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem confirmar." }, statusCode: 403);

            if (!sistema.AtualizarEstadoReserva(id, "Confirmada"))
                return Results.Json(new { erro = "Não foi possível confirmar a reserva." }, statusCode: 400);
            return Results.Json(new { sucesso = true });
        });

        // CANCELAR RESERVA (dono ou admin)
        app.MapPut("/reservas/{id:int}/cancelar", (int id) =>
        {
            Utilizador u = sistema.UtilizadorAutenticado;
            if (u == null)
                throw new NaoAutenticadoException("Tem de iniciar sessão.");

            bool ok;
            Cliente cliente = u as Cliente;
            if (cliente != null)
                ok = sistema.CancelarReserva(cliente, id);           // só cancela as suas
            else
                ok = sistema.AtualizarEstadoReserva(id, "Cancelada"); // admin

            if (!ok)
                return Results.Json(new { erro = "Não foi possível cancelar a reserva." }, statusCode: 400);
            return Results.Json(new { sucesso = true });
        });

        // ALTERAR RESERVA (dono ou admin)
        // O Sistema.AlterarReserva já chama GuardarDados() quando corre bem.
        app.MapPut("/reservas/{id:int}", (int id, NovaReserva d) =>
        {
            Utilizador u = sistema.UtilizadorAutenticado;
            if (u == null)
                throw new NaoAutenticadoException("Tem de iniciar sessão.");

            if (!TentarLerPedido(d, out DateTime dia, out TimeSpan horaInicio, out TimeSpan horaFim))
                return Results.Json(new { erro = "Dia ou hora inválidos." }, statusCode: 400);

            string erro = sistema.AlterarReserva(id, u, dia, horaInicio, horaFim);

            if (erro != null)
                return Results.Json(new { erro }, statusCode: 400);

            return Results.Json(new { sucesso = true });
        });
    }
}

/// <summary>
/// Representa os dados recebidos em JSON para criar ou alterar uma reserva.
/// </summary>

// Classe que recebe o JSON enviado pela página
public class NovaReserva
{
    /// <summary> Identificador do espaço desportivo a reservar. </summary>
    public int IdEspaco { get; set; }

    /// <summary> Data pretendida para a reserva. </summary>
    public string Dia { get; set; } = "";

    /// <summary> Hora de início da reserva (formato HH:mm).</summary>
    public string HoraInicio { get; set; } = "";

    /// <summary> Hora de fim da reserva (formato HH:mm). </summary>
    public string HoraFim { get; set; } = "";
}