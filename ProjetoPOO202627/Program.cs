var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex) when (ex is ReservaException || ex is EquipamentoException
        || ex is EspacoDesportivoException || ex is UtilizadorException
        || ex is DadosInvalidosException || ex is LoginInvalidoException
        || ex is NaoAutenticadoException || ex is AcessoNegadoException
        || ex is FicheiroDadosException)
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

app.UseStaticFiles();

// Os ficheiros de dados ficam na pasta Dados/ ao lado do .csproj
Sistema nossoSistema = new Sistema("Dados");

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

app.MapAuth(nossoSistema);
app.MapEspacos(nossoSistema);
app.MapEquipamentos(nossoSistema);
app.MapReservas(nossoSistema);
app.MapAdmin(nossoSistema);

app.Run();