/*

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

*/

Sistema nossoSistema = new Sistema();

// 1. Registo
nossoSistema.RegistarUtilizador("Ana", "ana@x.pt", "1234");
nossoSistema.RegistarAdministrador("Admin", "admin@x.pt", "admin");




/*
    // Email duplicado deve devolver null
Console.WriteLine($"Email duplicado devolve null: {nossoSistema.RegistarUtilizador("Outra", "ana@x.pt", "x") == null}");

// 2. Login
Utilizador loginOk = nossoSistema.EfetuarLogin("ana@x.pt", "1234");
Utilizador loginErrado = nossoSistema.EfetuarLogin("ana@x.pt", "errada");
Console.WriteLine($"Login correto: {(loginOk != null ? "OK" : "FALHOU")}");
Console.WriteLine($"Login errado devolve null: {loginErrado == null}");
Console.WriteLine($"Ana é Cliente: {loginOk is Cliente}");
Console.WriteLine($"Admin é Cliente: {nossoSistema.EfetuarLogin("admin@x.pt", "admin") is Cliente}");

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
