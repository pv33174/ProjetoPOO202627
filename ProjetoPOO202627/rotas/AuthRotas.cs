public static class AuthRotas
{
    public static void MapAuth(this WebApplication app, Sistema sistema)
    {
        // ---------- SESSÃO ----------

        // INICIAR SESSÃO
        app.MapPost("/sessao", (LoginPedido d) =>
        {
            if (string.IsNullOrWhiteSpace(d.Email) || string.IsNullOrWhiteSpace(d.PalavraPasse))
                return Results.Json(new { erro = "Email e palavra-passe são obrigatórios." }, statusCode: 400);

            if (!sistema.IniciarSessao(d.Email, d.PalavraPasse))
                return Results.Json(new { erro = "Email ou palavra-passe incorretos." }, statusCode: 401);

            Utilizador u = sistema.UtilizadorAutenticado;
            return Results.Json(new { sucesso = true, id = u.Id, nomeUtilizador = u.NomeUtilizador, tipoDeUtilizador = u.TipoDeUtilizador });
        });

        // ESTÁ AUTENTICADO?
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
        app.MapDelete("/sessao", () =>
        {
            sistema.TerminarSessao();
            return Results.Json(new { sucesso = true });
        });

        // ---------- REGISTO ----------

        // EMAIL JÁ EXISTE?
        app.MapGet("/utilizadores/email-existe", (string? email) =>
        {
            if (string.IsNullOrWhiteSpace(email))
                return Results.Json(new { erro = "O email é obrigatório." }, statusCode: 400);

            return Results.Json(new { existe = Utilizador.EmailJaExiste(sistema.Utilizadores, email) });
        });

        // REGISTAR CLIENTE (público)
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
        app.MapGet("/perfil", () =>
        {
            Utilizador u = sistema.UtilizadorAutenticado;
            if (u == null)
                return Results.Json(new { erro = "Tem de iniciar sessão." }, statusCode: 401);

            return Results.Json(new { id = u.Id, nomeUtilizador = u.NomeUtilizador, email = u.Email, tipoDeUtilizador = u.TipoDeUtilizador });
        });

        // ATUALIZAR PERFIL (campos vazios = mantém)
        app.MapPut("/perfil", (AtualizarPerfilPedido d) =>
        {
            Utilizador u = sistema.UtilizadorAutenticado;
            if (u == null)
                return Results.Json(new { erro = "Tem de iniciar sessão." }, statusCode: 401);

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
public class LoginPedido
{
    public string Email { get; set; } = "";
    public string PalavraPasse { get; set; } = "";
}

public class RegistoPedido
{
    public string NomeUtilizador { get; set; } = "";
    public string Email { get; set; } = "";
    public string PalavraPasse { get; set; } = "";
}

public class AtualizarPerfilPedido
{
    public string NovoNome { get; set; } = "";
    public string NovoEmail { get; set; } = "";
    public string NovaPalavraPasse { get; set; } = "";
}