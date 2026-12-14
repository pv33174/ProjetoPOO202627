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

    public static void MapReservas(this WebApplication app, Sistema sistema)
    {
        // VER TODAS AS RESERVAS (só admin)
        app.MapGet("/reservas", () =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver todas as reservas." }, statusCode: 403);

            return Results.Json(sistema.Reservas.Select(ParaDto).ToList());
        });

        // VER AS RESERVAS DE UM CLIENTE
        app.MapGet("/utilizadores/{id:int}/reservas", (int id) =>
        {
            var u = sistema.UtilizadorAutenticado;
            if (u == null)
                return Results.Json(new { erro = "Tem de iniciar sessão." }, statusCode: 401);

            if (u is Cliente && u.Id != id)
                return Results.Json(new { erro = "Só pode ver as suas reservas." }, statusCode: 403);

            var cliente = sistema.Utilizadores.FirstOrDefault(x => x.Id == id) as Cliente;
            if (cliente == null)
                return Results.Json(new { erro = "Cliente não encontrado." }, statusCode: 404);

            return Results.Json(sistema.ObterReservasDoUtilizador(cliente).Select(ParaDto).ToList());
        });

        // CRIAR RESERVA (só cliente)
        app.MapPost("/reservas", (NovaReserva d) =>
        {
            if (sistema.UtilizadorAutenticado is not Cliente cliente)
                return Results.Json(new { erro = "Só clientes com sessão iniciada podem reservar." }, statusCode: 403);

            var espaco = sistema.Espacos.FirstOrDefault(e => e.IdEspaco == d.IdEspaco);
            if (espaco == null)
                return Results.Json(new { erro = "Espaço não encontrado." }, statusCode: 404);

            var criada = sistema.CriarReserva(cliente, espaco,
                DateTime.Parse(d.Dia), TimeSpan.Parse(d.HoraInicio), TimeSpan.Parse(d.HoraFim));

            if (criada == null)
                return Results.Json(new { erro = "Não foi possível criar a reserva (horário ocupado, no passado ou espaço indisponível)." }, statusCode: 400);

            return Results.Json(ParaDto(criada));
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
            var u = sistema.UtilizadorAutenticado;
            if (u == null)
                return Results.Json(new { erro = "Tem de iniciar sessão." }, statusCode: 401);

            bool ok;
            if (u is Cliente cliente)
                ok = sistema.CancelarReserva(cliente, id);          // só cancela as suas
            else
                ok = sistema.AtualizarEstadoReserva(id, "Cancelada"); // admin

            if (!ok)
                return Results.Json(new { erro = "Não foi possível cancelar a reserva." }, statusCode: 400);

            return Results.Json(new { sucesso = true });
        });
    }
}

public record NovaReserva(int IdEspaco, string Dia, string HoraInicio, string HoraFim);