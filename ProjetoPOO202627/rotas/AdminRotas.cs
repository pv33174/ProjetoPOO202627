using System.Globalization;

public static class AdminRotas
{
    // Utilizador "limpo" (sem palavra-passe)
    private static object ParaDto(Utilizador u)
    {
        return new
        {
            id = u.Id,
            nomeUtilizador = u.NomeUtilizador,
            email = u.Email,
            tipoDeUtilizador = u.TipoDeUtilizador
        };
    }

    // Reserva "limpa" (sem palavra-passe)
    private static object ReservaParaDto(Reserva r)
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

    public static void MapAdmin(this WebApplication app, Sistema sistema)
    {
        // ---------- UTILIZADORES (só admin) ----------

        // LISTAR TODOS + pesquisar por email ("contém", sem maiúsculas)
        // Exemplos: /utilizadores   /utilizadores?email=ana
        app.MapGet("/utilizadores", (string? email) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver utilizadores." }, statusCode: 403);

            IEnumerable<Utilizador> lista = sistema.Utilizadores;

            if (!string.IsNullOrWhiteSpace(email))
                lista = lista.Where(u => u.Email.Contains(email, StringComparison.OrdinalIgnoreCase));

            return Results.Json(lista.Select(ParaDto).ToList());
        });

        // OBTER UTILIZADOR POR ID
        app.MapGet("/utilizadores/{id:int}", (int id) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver utilizadores." }, statusCode: 403);

            var u = sistema.Utilizadores.FirstOrDefault(x => x.Id == id);
            if (u == null)
                return Results.Json(new { erro = "Utilizador não encontrado." }, statusCode: 404);

            return Results.Json(ParaDto(u));
        });

        // ---------- ESTATÍSTICAS (só admin) ----------

        // TOTAL DE RESERVAS
        app.MapGet("/estatisticas/reservas/total", () =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver estatísticas." }, statusCode: 403);

            var rel = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            return Results.Json(new { total = rel.ObterTotalReservas() });
        });

        // RESERVAS POR ESPAÇO
        app.MapGet("/estatisticas/reservas/por-espaco/{idEspaco:int}", (int idEspaco) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver estatísticas." }, statusCode: 403);

            var espaco = sistema.Espacos.FirstOrDefault(e => e.IdEspaco == idEspaco);
            if (espaco == null)
                return Results.Json(new { erro = "Espaço não encontrado." }, statusCode: 404);

            var rel = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            return Results.Json(new { idEspaco = idEspaco, nomeEspaco = espaco.NomeEspaco, total = rel.ObterReservasPorEspaco(espaco) });
        });

        // RESERVAS ENTRE DUAS DATAS
        // Exemplo: /estatisticas/reservas/periodo?inicio=2027-01-01&fim=2027-01-31
        app.MapGet("/estatisticas/reservas/periodo", (string? inicio, string? fim) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver estatísticas." }, statusCode: 403);

            if (!DateTime.TryParseExact(inicio, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var di) ||
                !DateTime.TryParseExact(fim, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var df))
                return Results.Json(new { erro = "Indique inicio e fim no formato aaaa-mm-dd." }, statusCode: 400);

            var rel = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            return Results.Json(rel.ObterReservasPorPeriodoData(di, df).Select(ReservaParaDto).ToList());
        });

        // ESPAÇO MAIS UTILIZADO
        app.MapGet("/estatisticas/espaco-mais-utilizado", () =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver estatísticas." }, statusCode: 403);

            var rel = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            var espaco = rel.ObterEspacoMaisUtilizado();

            if (espaco == null || rel.ObterReservasPorEspaco(espaco) == 0)
                return Results.Json(new { erro = "Ainda não há reservas." }, statusCode: 404);

            return Results.Json(new
            {
                idEspaco = espaco.IdEspaco,
                nomeEspaco = espaco.NomeEspaco,
                total = rel.ObterReservasPorEspaco(espaco)
            });
        });
    }
}