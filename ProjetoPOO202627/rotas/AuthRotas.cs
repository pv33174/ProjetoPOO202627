/// <summary>
/// Define as rotas HTTP de autenticação, registo e perfil.
/// </summary>
public static class AuthRotas
{
    /// <summary>
    /// Regista na aplicação as rotas de sessão, registo e perfil.
    /// </summary>
    /// <param name="app">Aplicação web onde as rotas são registadas.</param>
    /// <param name="sistema">Sistema que guarda os utilizadores e a sessão atual.</param>
    public static void MapAuth(this WebApplication app, Sistema sistema)
    {
        // ---------- SESSÃO ----------

        // INICIAR SESSÃO
        // POST /sessao
        // Recebe: Email, PalavraPasse.
        // Devolve: id, nome e tipo do utilizador. 400 se faltar algum campo.
        app.MapPost("/sessao", (LoginPedido d) =>
        {
            if (string.IsNullOrWhiteSpace(d.Email) || string.IsNullOrWhiteSpace(d.PalavraPasse))
                return Results.Json(new { erro = "Email e palavra-passe são obrigatórios." }, statusCode: 400);

            sistema.IniciarSessao(d.Email, d.PalavraPasse);

            Utilizador u = sistema.UtilizadorAutenticado;
            return Results.Json(new { sucesso = true, id = u.Id, nomeUtilizador = u.NomeUtilizador, tipoDeUtilizador = u.TipoDeUtilizador });
        });

        // ESTÁ AUTENTICADO?
        // GET /sessao
        // Devolve autenticado = false, ou autenticado = true com os dados do utilizador.
        app.MapGet("/sessao", () =>
        {
            Utilizador u = sistema.UtilizadorAutenticado;
            if (u == null)
                return Results.Json(new { autenticado = false });

            return Results.Json(new
            {
                autenticado = true,
                id = u.Id,
                nomeUtilizador = u.NomeUtilizador,
                tipoDeUtilizador = u.TipoDeUtilizador
            });
        });

        // TERMINAR SESSÃO
        // DELETE /sessao
        // Termina a sessão atual. Devolve sucesso = true.
        app.MapDelete("/sessao", () =>
        {
            sistema.TerminarSessao();
            return Results.Json(new { sucesso = true });
        });

        // ---------- REGISTO ----------

        // EMAIL JÁ EXISTE?
        // GET /utilizadores/email-existe?email=...
        // Devolve existe = true/false. 400 se o email estiver vazio.
        app.MapGet("/utilizadores/email-existe", (string? email) =>
        {
            if (string.IsNullOrWhiteSpace(email))
                return Results.Json(new { erro = "O email é obrigatório." }, statusCode: 400);

            return Results.Json(new { existe = Utilizador.EmailJaExiste(sistema.Utilizadores, email) });
        });

        // REGISTAR CLIENTE (público)
        // POST /clientes
        // Recebe: NomeUtilizador, Email, PalavraPasse.
        // Devolve: os dados do novo cliente.
        // Erros: 400 se faltar algum campo ou o registo falhar; 409 se o email já existir.
        app.MapPost("/clientes", (RegistoPedido d) =>
        {
            if (string.IsNullOrWhiteSpace(d.NomeUtilizador))
                return Results.Json(new { erro = "O nome não pode estar vazio." }, statusCode: 400);

            if (string.IsNullOrWhiteSpace(d.Email))
                return Results.Json(new { erro = "O email não pode estar vazio." }, statusCode: 400);

            if (string.IsNullOrWhiteSpace(d.PalavraPasse))
                return Results.Json(new { erro = "A palavra-passe não pode estar vazia." }, statusCode: 400);

            if (Utilizador.EmailJaExiste(sistema.Utilizadores, d.Email))
                return Results.Json(new { erro = "Este email já existe." }, statusCode: 409);

            Utilizador novo = Utilizador.RegistarCliente(sistema, d.NomeUtilizador, d.Email, d.PalavraPasse);
            if (novo == null)
                return Results.Json(new { erro = "Não foi possível registar o cliente." }, statusCode: 400);

            return Results.Json(new { id = novo.Id, nomeUtilizador = novo.NomeUtilizador, email = novo.Email, tipoDeUtilizador = novo.TipoDeUtilizador });
        });

        // REGISTAR ADMINISTRADOR (só um admin autenticado)
        // POST /administradores
        // Recebe: NomeUtilizador, Email, PalavraPasse.
        // Devolve: os dados do novo administrador.
        // Erros: 403 se não for administrador; 400 se faltar algum campo ou o registo falhar;
        // 409 se o email já existir.
        app.MapPost("/administradores", (RegistoPedido d) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem registar administradores." }, statusCode: 403);

            if (string.IsNullOrWhiteSpace(d.NomeUtilizador))
                return Results.Json(new { erro = "O nome não pode estar vazio." }, statusCode: 400);

            if (string.IsNullOrWhiteSpace(d.Email))
                return Results.Json(new { erro = "O email não pode estar vazio." }, statusCode: 400);

            if (string.IsNullOrWhiteSpace(d.PalavraPasse))
                return Results.Json(new { erro = "A palavra-passe não pode estar vazia." }, statusCode: 400);

            if (Utilizador.EmailJaExiste(sistema.Utilizadores, d.Email))
                return Results.Json(new { erro = "Este email já existe." }, statusCode: 409);

            Utilizador novo = Utilizador.RegistarAdministrador(sistema, d.NomeUtilizador, d.Email, d.PalavraPasse);
            if (novo == null)
                return Results.Json(new { erro = "Não foi possível registar o administrador." }, statusCode: 400);

            return Results.Json(new { id = novo.Id, nomeUtilizador = novo.NomeUtilizador, email = novo.Email, tipoDeUtilizador = novo.TipoDeUtilizador });
        });

        // ---------- PERFIL ----------

        // MOSTRAR PERFIL (sem palavra-passe)
        // GET /perfil
        // Devolve os dados do utilizador autenticado, sem a palavra-passe.
        // Lança NaoAutenticadoException se não houver sessão.
        app.MapGet("/perfil", () =>
        {
            Utilizador u = sistema.UtilizadorAutenticado;
            if (u == null)
                throw new NaoAutenticadoException("Tem de iniciar sessão.");

            return Results.Json(new { id = u.Id, nomeUtilizador = u.NomeUtilizador, email = u.Email, tipoDeUtilizador = u.TipoDeUtilizador });
        });

        // ATUALIZAR PERFIL (campos vazios = mantém)
        // PUT /perfil
        // Recebe: NovoNome, NovoEmail, NovaPalavraPasse (campos vazios mantêm o valor atual).
        // Devolve: os dados atualizados. 409 se o novo email já existir.
        // Lança NaoAutenticadoException se não houver sessão.
        app.MapPut("/perfil", (AtualizarPerfilPedido d) =>
        {
            Utilizador u = sistema.UtilizadorAutenticado;
            if (u == null)
                throw new NaoAutenticadoException("Tem de iniciar sessão.");

            if (!string.IsNullOrWhiteSpace(d.NovoEmail) &&
                d.NovoEmail.ToLower() != u.Email.ToLower() &&
                Utilizador.EmailJaExiste(sistema.Utilizadores, d.NovoEmail))
                return Results.Json(new { erro = "Este email já existe." }, statusCode: 409);

            u.AtualizarPerfil(sistema, u, d.NovoNome, d.NovoEmail, d.NovaPalavraPasse);

            return Results.Json(new { id = u.Id, nomeUtilizador = u.NomeUtilizador, email = u.Email, tipoDeUtilizador = u.TipoDeUtilizador });
        });
    }
}

// Classes que recebem o JSON enviado pela página
/// <summary>
/// Dados enviados para iniciar sessão.
/// </summary>
public class LoginPedido
{
    /// <summary>
    /// Email do utilizador.
    /// </summary>
    public string Email { get; set; } = "";

    /// <summary>
    /// Palavra-passe.
    /// </summary>
    public string PalavraPasse { get; set; } = "";
}

/// <summary>
/// Dados enviados para registar um cliente ou administrador.
/// </summary>
public class RegistoPedido
{
    /// <summary>
    /// Nome de utilizador.
    /// </summary>
    public string NomeUtilizador { get; set; } = "";

    /// <summary>
    /// Email do utilizador.
    /// </summary>
    public string Email { get; set; } = "";

    /// <summary>
    /// Palavra-passe.
    /// </summary>
    public string PalavraPasse { get; set; } = "";
}

/// <summary>
/// Dados enviados para atualizar o perfil. Um campo vazio mantém o valor atual.
/// </summary>
public class AtualizarPerfilPedido
{
    /// <summary>
    /// Novo nome.
    /// </summary>
    public string NovoNome { get; set; } = "";

    /// <summary>
    /// Novo email.
    /// </summary>
    public string NovoEmail { get; set; } = "";

    /// <summary>
    /// Nova palavra-passe.
    /// </summary>
    public string NovaPalavraPasse { get; set; } = "";
}