public static class ReservasRotas
{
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

    // Converte um texto "HH:mm" (ou "HH:mm:ss") numa hora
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
                return Results.Json(new { erro = "Tem de iniciar sessão." }, statusCode: 401);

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
            Cliente cliente = sistema.UtilizadorAutenticado as Cliente;
            if (cliente == null)
                return Results.Json(new { erro = "Só clientes com sessão iniciada podem reservar." }, statusCode: 403);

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
                return Results.Json(new { erro = "Espaço não encontrado." }, statusCode: 404);

            try
            {
                Reserva criada = sistema.CriarReserva(cliente, espaco, dia, horaInicio, horaFim);
                return Results.Json(ReservaParaJson(criada));
            }
            catch (ReservaException ex)
            {
                return Results.Json(new { erro = ex.Message }, statusCode: 400);
            }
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
                return Results.Json(new { erro = "Tem de iniciar sessão." }, statusCode: 401);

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
                return Results.Json(new { erro = "Tem de iniciar sessão." }, statusCode: 401);

            if (!TentarLerPedido(d, out DateTime dia, out TimeSpan horaInicio, out TimeSpan horaFim))
                return Results.Json(new { erro = "Dia ou hora inválidos." }, statusCode: 400);

            string erro = sistema.AlterarReserva(id, u, dia, horaInicio, horaFim);

            if (erro != null)
                return Results.Json(new { erro }, statusCode: 400);

            return Results.Json(new { sucesso = true });
        });
    }
}

// Classe que recebe o JSON enviado pela página
public class NovaReserva
{
    public int IdEspaco { get; set; }
    public string Dia { get; set; } = "";
    public string HoraInicio { get; set; } = "";
    public string HoraFim { get; set; } = "";
}