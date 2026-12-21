var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
     catch (Exception ex) when (ex is ReservaException || ex is EquipamentoException || ex is EspacoDesportivoException || ex is UtilizadorException)
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsJsonAsync(new { erro = ex.Message });
    }
});

app.UseStaticFiles();

// Os ficheiros de dados ficam na pasta Dados/ ao lado do .csproj
Sistema nossoSistema = new Sistema("Dados");

// Carregar ANTES de arrancar o servidor
nossoSistema.CarregarDados();

// Garante o administrador por omissão (e dados de demonstração na 1.ª execução)
nossoSistema.GarantirDadosIniciais();

app.MapAuth(nossoSistema);
app.MapEspacos(nossoSistema);
app.MapEquipamentos(nossoSistema);
app.MapReservas(nossoSistema);
app.MapAdmin(nossoSistema);

app.Run();