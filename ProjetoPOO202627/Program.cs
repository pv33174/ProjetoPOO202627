/*

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

*/

Sistema nossoSistema = new Sistema();

// Registo
Cliente novoUtilizador = utilizador.RegistarCliente(nossoSistema, "ana", "ana@x.pt", "1234");
if (novoUtilizador != null)
{
    nossoSistema.UtilizadorAutenticado = novoUtilizador;
}

// Login
Utilizador logadoUtilizador = utilizador.EfetuarLogin(nossoSistema.Utilizadores, "ana@x.pt", "1234");
if (logadoUtilizador != null)
{
    nossoSistema.UtilizadorAutenticado = logadoUtilizador;
}
else
{
    Console.WriteLine("Credenciais inválidas.");
}

// Opção "Ver as minhas reservas"
if (sistema.UtilizadorAutenticado is Cliente cliente)
{
    cliente.MostrarReservas(sistema);
}
else
{
    Console.WriteLine("Apenas clientes autenticados podem ver reservas.");
}


MostrarPerfil(logadoUtilizador);

/*


// 3. Reservas (espaço fica a null só para testar)
nossoSistema.Reservas.Add(new Reserva(1, (Cliente)cliente, null, DateTime.Today, new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), "Confirmada"));
Console.WriteLine($"Reservas da Ana (esperado 1): {nossoSistema.ObterReservasDoUtilizador(cliente).Count}");
Console.WriteLine($"Reservas do Admin (esperado 0): {nossoSistema.ObterReservasDoUtilizador(admin).Count}");

// 4. Alterar dados
nossoSistema.AtualizarPerfil(cliente, "Ana Silva", "ana.silva@x.pt", "novaPass");
Console.WriteLine($"Perfil atualizado: {cliente.NomeUtilizador}, {cliente.Email}");
Console.WriteLine($"Login com dados novos: {(nossoSistema.EfetuarLogin("ana.silva@x.pt", "novaPass") != null ? "OK" : "FALHOU")}");

// Email de outro utilizador deve dar erro
try
{
    nossoSistema.AtualizarPerfil(cliente, "Ana", "admin@x.pt", "x");
    Console.WriteLine("Email repetido: FALHOU (não lançou erro)");
}
catch (InvalidOperationException)
{
    Console.WriteLine("Email repetido lança erro: OK");
}

*/
