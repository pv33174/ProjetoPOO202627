// =====================================================================
// Ponto de entrada da aplicação web.
// Configura o tratamento de erros, carrega os dados e regista as rotas.
// =====================================================================

// Cria a aplicação web
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Middleware de tratamento de erros: apanha as SistemaException
// lançadas pelas rotas e devolve-as como JSON { erro = "..." }
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (SistemaException ex)
    {
        // Cada tipo de exceção corresponde a um código HTTP
        context.Response.StatusCode = ex switch
        {
            LoginInvalidoException => 401,
            NaoAutenticadoException => 401,
            AcessoNegadoException => 403,
            EspacoInexistenteException => 404,
            ReservaNaoEncontradaException => 404,
            EquipamentoInexistenteException => 404,
            ConflitoHorarioException => 409,
            FicheiroDadosException => 500,
            _ => 400   // restantes: dados inválidos, estados inválidos, etc.
        };

        await context.Response.WriteAsJsonAsync(new { erro = ex.Message });
    }
});

// Disponibiliza os ficheiros estáticos (HTML, CSS e JavaScript)
app.UseStaticFiles();

// Os ficheiros de dados ficam na pasta Dados/ ao lado do .csproj
Sistema nossoSistema = new Sistema("Database");

// Carrega os dados e garante que existem os dados iniciais.
// Se um ficheiro de dados falhar, a aplicação não arranca.
try
{
    nossoSistema.CarregarDados();
    nossoSistema.GarantirDadosIniciais();
}
catch (FicheiroDadosException ex)
{
    Console.WriteLine("[Dados] Não foi possível iniciar: " + ex.Message);
    return;
}

// Regista as rotas de cada área da aplicação
app.MapAuth(nossoSistema);
app.MapEspacos(nossoSistema);
app.MapEquipamentos(nossoSistema);
app.MapReservas(nossoSistema);
app.MapAdmin(nossoSistema);

// Inicia o servidor
app.Run();