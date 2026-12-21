var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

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