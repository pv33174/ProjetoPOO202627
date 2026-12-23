using System.Globalization;



/// <summary>
/// Define as rotas da API reservadas ao administrador (utilizadores e estatísticas).
/// </summary>
public static class AdminRotas
{
     /// <summary>
    /// Converte um utilizador num objeto para JSON, sem a palavra-passe.
    /// </summary>
    /// 
    /// <param name="u">Utilizador a converter.</param>
    /// 
    /// <returns>Objeto com o id, nome de utilizador, email e tipo de utilizador.</returns>
    /// 
    private static object UtilizadorParaJson(Utilizador u)
    {
        return new
        {
            id = u.Id,
            nomeUtilizador = u.NomeUtilizador,
            email = u.Email,
            tipoDeUtilizador = u.TipoDeUtilizador
        };
    }


     /// <summary>
    /// Regista na aplicação as rotas de administração.
    /// </summary>
    /// 
    /// <param name="app">Aplicação web onde as rotas são registadas.</param>
    /// <param name="sistema">Sistema com os utilizadores, espaços e reservas.</param>


    public static void MapAdmin(this WebApplication app, Sistema sistema)
    {
        // ---------- UTILIZADORES (só admin) ----------



        /// <summary>
        /// Lista todos os utilizadores, com pesquisa opcional por email
        /// (contém, sem distinguir maiúsculas).
        /// Exemplos: /utilizadores   /utilizadores?email=ana
        /// </summary>

        /// <param name="email">Texto a pesquisar no email (opcional).</param>

        /// <returns>Lista de utilizadores, ou erro 403 se não for administrador.</returns>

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
                    resultado.Add(UtilizadorParaJson(u));
                }
            }

            return Results.Json(resultado);
        });


        /// <summary>
        /// Obtém um utilizador pelo seu id.
        /// </summary>
        /// 
        /// <param name="id">Id do utilizador.</param>
        /// 
        /// <returns>O utilizador, erro 403 se não for administrador
        /// ou erro 404 se o utilizador não existir.</returns>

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

            return Results.Json(UtilizadorParaJson(encontrado));
        });





        /// <summary> Remove um utilizador./// </summary>
        /// 
        /// <param name="id">Id do utilizador a remover.</param>
        /// 
        /// <returns>Mensagem de sucesso, erro 403 se não for administrador
        /// ou erro 400 se o sistema não permitir a remoção.</returns>



        // REMOVER UTILIZADOR
        app.MapDelete("/utilizadores/{id:int}", (int id) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem remover utilizadores." }, statusCode: 403);

            string erro = sistema.RemoverUtilizador(id);

            if (erro != null)
                return Results.Json(new { erro = erro }, statusCode: 400);

            return Results.Json(new { mensagem = "Utilizador removido com sucesso.", id = id });
        });



















        // ---------- ESTATÍSTICAS (só admin) ----------

        /// <summary> Obtém o número total de reservas </summary>
        /// 
        /// <returns>O total de reservas, ou erro 403 se não for administrador.</returns>

        app.MapGet("/estatisticas/reservas/total", () =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver estatísticas." }, statusCode: 403);

            RelatorioEstatisticas relatorio = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            return Results.Json(new { total = relatorio.ObterTotalReservas() });
        });

        /// <summary> Obtém o número de reservas de um espaço. </summary>
        /// 
        /// <param name="idEspaco">Id do espaço desportivo.</param>
        /// 
        /// <returns>Id, nome e total de reservas do espaço,
        /// ou erro 403 se não for administrador.</returns>
        /// 
        /// <exception cref="EspacoInexistenteException">O espaço não existe.</exception>
        /// 
        /// 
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
                throw new EspacoInexistenteException("Espaço não encontrado.");

            RelatorioEstatisticas relatorio = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            return Results.Json(new
            {
                idEspaco = idEspaco,
                nomeEspaco = espaco.NomeEspaco,
                total = relatorio.ObterReservasPorEspaco(espaco)
            });
        });




        /// <summary> Obtém as reservas entre duas datas.
        /// Exemplo: /estatisticas/reservas/periodo?inicio=2027-01-01&fim=2027-01-31
        /// </summary>
        /// 
        /// <param name="inicio">Data de início (aaaa-mm-dd).</param>
        /// <param name="fim">Data de fim (aaaa-mm-dd).</param>
        /// 
        /// <returns>Lista de reservas do período, erro 403 se não for administrador
        /// ou erro 400 se uma data tiver um formato inválido.</returns>
 
        app.MapGet("/estatisticas/reservas/periodo", (string inicio, string fim) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver estatísticas." }, statusCode: 403);

            DateTime dataInicio;
            DateTime dataFim;

            try
            {
                dataInicio = Convert.ToDateTime(inicio);
                dataFim = Convert.ToDateTime(fim);
            }
            catch (FormatException)
            {
                return Results.Json(new { erro = "Indique inicio e fim no formato aaaa-mm-dd." }, statusCode: 400);
            }

            RelatorioEstatisticas relatorio = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            List<Reserva> reservas = relatorio.ObterReservasPorPeriodoData(dataInicio, dataFim);

            List<object> resultado = new List<object>();
            foreach (Reserva r in reservas)
            {
                resultado.Add(ReservasRotas.ReservaParaJson(r));
            }

            return Results.Json(resultado);
        });

        /// <summary>
        /// Obtém a taxa de ocupação dos espaços num período.
        /// </summary>
        /// 
        /// <param name="inicio">Data de início do período.</param>
        /// <param name="fim">Data de fim do período.</param>
        /// 
        /// <returns>As taxas de ocupação, erro 403 se não for administrador
        /// ou erro 400 se os dados forem inválidos.</returns>



        app.MapGet("/estatisticas/taxa-ocupacao", (DateTime inicio, DateTime fim) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver estatísticas." }, statusCode: 403);

            RelatorioEstatisticas relatorio = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            try
            {
                return Results.Json(relatorio.ObterTaxaOcupacaoTodos(inicio, fim, sistema.Espacos, sistema.Reservas));
            }
            catch (DadosInvalidosException ex)
            {
                return Results.Json(new { erro = ex.Message }, statusCode: 400);
            }
        });

        /// <summary>
        /// Obtém o ranking dos espaços mais utilizados.
        /// </summary>
        /// 
        /// <returns>O ranking dos espaços, ou erro 403 se não for administrador.</returns>
        
         
        app.MapGet("/estatisticas/espacos-mais-utilizados", () =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem ver estatísticas." }, statusCode: 403);

            RelatorioEstatisticas relatorio = new RelatorioEstatisticas(sistema.Reservas, sistema.Espacos);
            return Results.Json(relatorio.ObterEspacosMaisUtilizados());
        });
    }
}