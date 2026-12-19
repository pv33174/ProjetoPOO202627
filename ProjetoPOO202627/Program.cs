var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseStaticFiles();

Sistema nossoSistema = new Sistema();

// Admin inicial (único jeito de criar o 1º admin)
Utilizador.RegistarAdministrador(nossoSistema, "Admin", "admin@teste.pt", "1234");
Utilizador.RegistarCliente(nossoSistema, "Ana", "ana@teste.pt", "abc");
nossoSistema.IniciarSessao("admin@teste.pt", "1234");   // só para poder criar os dados de teste

nossoSistema.AdicionarEspaco("Campo de Padel 1", "Padel", "Lisboa", 4, "Disponivel");
nossoSistema.AdicionarEquipamento("Raquete", "Padel", 10);
nossoSistema.AdicionarEquipamento("Bola", "Padel", 20);

nossoSistema.TerminarSessao();   // o servidor começa sem sessão

app.MapAuth(nossoSistema);
app.MapEspacos(nossoSistema);
app.MapEquipamentos(nossoSistema);
app.MapReservas(nossoSistema);
app.MapAdmin(nossoSistema);

app.Run();









if (!nossoSistema.CarregarDados())
{
    // Primeira execução: criar dados iniciais
    Utilizador.RegistarAdministrador(nossoSistema, "Admin", "admin@teste.pt", "1234");
    Utilizador.RegistarCliente(nossoSistema, "Ana", "ana@teste.pt", "abc");
    nossoSistema.IniciarSessao("admin@teste.pt", "1234");

    nossoSistema.AdicionarEspaco("Campo de Padel 1", "Padel", "Lisboa", 4, "Disponivel");
    nossoSistema.AdicionarEquipamento("Raquete", "Padel", 10);
    nossoSistema.AdicionarEquipamento("Bola", "Padel", 20);

    nossoSistema.TerminarSessao();
    nossoSistema.GuardarDados();
}