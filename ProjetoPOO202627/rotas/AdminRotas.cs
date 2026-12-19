using System.Globalization;

public static class AdminRotas
{
    // Utilizador sem a palavra-passe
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

    // Reserva sem a palavra-passe do cliente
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

        // LISTAR TODOS + pesquisar por email (contém, sem distinguir maiúsculas)
        // Exemplos: /utilizadores   /utilizadores?email=ana
        app.MapGet("/utilizadores", (string? email) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver utilizadores." }, statusCode: 403);

            List<object> resultado = new List<object>();

            foreach (Utilizador u in sistema.Utilizadores)
            {
                bool corresponde = true;

                if (!string.IsNullOrWhiteSpace(email) &&
                    !u.Email.ToLower().Contains(email.ToLower()))
                {
                    corresponde = false;
                }

                if (corresponde)
                {
                    resultado.Add(ParaDto(u));
                }
            }

            return Results.Json(resultado);
        });

        // OBTER UTILIZADOR POR ID
        app.MapGet("/utilizadores/{id:int}", (int id) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver utilizadores." }, statusCode: 403);

            Utilizador encontrado = null;

            foreach (Utilizador u in sistema.Utilizadores)
            {
                if (u.Id == id)
                {
                    encontrado = u;
                    break;
                }
            }

            if (encontrado == null)
                return Results.Json(new { erro = "Utilizador não encontrado." }, statusCode: 404);

            return Results.Json(ParaDto(encontrado));
        });









        // REMOVER UTILIZADOR
        app.MapDelete("/utilizadores/{id:int}", (int id) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem remover utilizadores." }, statusCode: 403);

            try
            {
                sistema.RemoverUtilizador(id);
                return Results.Json(new { mensagem = "Utilizador removido com sucesso.", id = id });
            }
            catch (UtilizadorInexistenteException)
            {
                return Results.Json(new { erro = "Utilizador não encontrado." }, statusCode: 404);
            }
            catch (InvalidOperationException ex)
            {
                return Results.Json(new { erro = ex.Message }, statusCode: 409);
            }
        });






        // ---------- ESTATÍSTICAS (só admin) ----------

        // TOTAL DE RESERVAS
        app.MapGet("/estatisticas/reservas/total", () =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver estatísticas." }, statusCode: 403);

            RelatorioEstatisticas relatorio = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            return Results.Json(new { total = relatorio.ObterTotalReservas() });
        });

        // RESERVAS POR ESPAÇO
        app.MapGet("/estatisticas/reservas/por-espaco/{idEspaco:int}", (int idEspaco) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver estatísticas." }, statusCode: 403);

            EspacoDesportivo espaco = null;

            foreach (EspacoDesportivo e in sistema.Espacos)
            {
                if (e.IdEspaco == idEspaco)
                {
                    espaco = e;
                    break;
                }
            }

            if (espaco == null)
                return Results.Json(new { erro = "Espaço não encontrado." }, statusCode: 404);

            RelatorioEstatisticas relatorio = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            return Results.Json(new
            {
                idEspaco = idEspaco,
                nomeEspaco = espaco.NomeEspaco,
                total = relatorio.ObterReservasPorEspaco(espaco)
            });
        });

        // RESERVAS ENTRE DUAS DATAS
        // Exemplo: /estatisticas/reservas/periodo?inicio=2027-01-01&fim=2027-01-31
        app.MapGet("/estatisticas/reservas/periodo", (string inicio, string fim) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver estatísticas." }, statusCode: 403);

            DateTime dataInicio;
            DateTime dataFim;

            bool inicioValido = DateTime.TryParseExact(inicio, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out dataInicio);
            bool fimValido = DateTime.TryParseExact(fim, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out dataFim);

            if (!inicioValido || !fimValido)
                return Results.Json(new { erro = "Indique inicio e fim no formato aaaa-mm-dd." }, statusCode: 400);

            RelatorioEstatisticas relatorio = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            List<Reserva> reservas = relatorio.ObterReservasPorPeriodoData(dataInicio, dataFim);

            List<object> resultado = new List<object>();
            foreach (Reserva r in reservas)
            {
                resultado.Add(ReservaParaDto(r));
            }

            return Results.Json(resultado);
        });

        // ESPAÇO MAIS UTILIZADO
        /*app.MapGet("/estatisticas/espaco-mais-utilizado", () =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver estatísticas." }, statusCode: 403);

            //RelatorioEstatisticas relatorio = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            //EspacoDesportivo espaco = relatorio.ObterEspacoMaisUtilizado();

            app.MapGet("/estatisticas/espacos-mais-utilizados", () =>
            {
                RelatorioEstatisticas relatorio = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
                return Results.Json(relatorio.ObterEspacosMaisUtilizados());
            });

            if (espaco == null || relatorio.ObterReservasPorEspaco(espaco) == 0)
                return Results.Json(new { erro = "Ainda não há reservas." }, statusCode: 404);

            return Results.Json(new
            {
                idEspaco = espaco.IdEspaco,
                nomeEspaco = espaco.NomeEspaco,
                total = relatorio.ObterReservasPorEspaco(espaco)
            });
        }); */

        // ESPAÇOS MAIS UTILIZADOS (ranking)
        app.MapGet("/estatisticas/espacos-mais-utilizados", () =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver estatísticas." }, statusCode: 403);

            RelatorioEstatisticas relatorio = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            return Results.Json(relatorio.ObterEspacosMaisUtilizados());
        });
    }


















    
}