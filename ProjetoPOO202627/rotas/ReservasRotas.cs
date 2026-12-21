public static class ReservasRotas
{
    // Converte a reserva para um objeto simples (sem palavra-passe)
    private static object ParaDto(Reserva r)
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
    private static List<object> ListaParaDto(List<Reserva> reservas)
    {
        List<object> resultado = new List<object>();
        foreach (Reserva r in reservas)
        {
            resultado.Add(ParaDto(r));
        }
        return resultado;
    }

    // Lê o dia e as horas enviados pela página sem rebentar (devolve false se algo vier inválido)
    private static bool TentarLerPedido(NovaReserva d, out DateTime dia, out TimeSpan inicio, out TimeSpan fim)
    {
        dia = DateTime.MinValue;
        inicio = TimeSpan.Zero;
        fim = TimeSpan.Zero;

        if (d == null)
            return false;

        if (!DateTime.TryParse(d.Dia, out dia))
            return false;

        if (!TimeSpan.TryParse(d.HoraInicio, out inicio))
            return false;

        if (!TimeSpan.TryParse(d.HoraFim, out fim))
            return false;

        // As horas têm de estar dentro de um dia (00:00 a 23:59)
        if (inicio < TimeSpan.Zero || inicio >= TimeSpan.FromHours(24))
            return false;
        if (fim < TimeSpan.Zero || fim >= TimeSpan.FromHours(24))
            return false;

        return true;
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
                return Results.Json(ListaParaDto(sistema.Reservas));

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

            return Results.Json(ListaParaDto(filtradas));
        });

        // VER AS RESERVAS DE UM CLIENTE
        app.MapGet("/utilizadores/{id:int}/reservas", (int id) =>
        {
            Utilizador u = sistema.UtilizadorAutenticado;
            if (u == null)
                return Results.Json(new { erro = "Tem de iniciar sessão." }, statusCode: 401);

            if (u is Cliente && u.Id != id)
                return Results.Json(new { erro = "Só pode ver as suas reservas." }, statusCode: 403);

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

            sistema.AtualizarEstadosReservas();
            return Results.Json(ListaParaDto(sistema.ObterReservasDoUtilizador(cliente)));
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

            Reserva criada = sistema.CriarReserva(cliente, espaco, dia, horaInicio, horaFim);

            if (criada == null)
                return Results.Json(new { erro = "Não foi possível criar a reserva (horário ocupado, no passado ou espaço indisponível)." }, statusCode: 400);

            sistema.GuardarDados();
            return Results.Json(ParaDto(criada));
        });

        // CONFIRMAR RESERVA (só admin)
        app.MapPut("/reservas/{id:int}/confirmar", (int id) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem confirmar." }, statusCode: 403);

            if (!sistema.AtualizarEstadoReserva(id, "Confirmada"))
                return Results.Json(new { erro = "Não foi possível confirmar a reserva." }, statusCode: 400);

            sistema.GuardarDados();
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

            sistema.GuardarDados();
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