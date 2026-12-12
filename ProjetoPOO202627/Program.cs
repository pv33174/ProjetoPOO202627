/*

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

*/

Sistema nossoSistema = new Sistema();

// Registo
Utilizador novoUtilizador = Utilizador.RegistarAdministrador(nossoSistema, "ana", "ana@x.pt", "1234");

// Inicializar sessão (login)
nossoSistema.IniciarSessao("ana@x.pt", "1234");

novoUtilizador.MostrarPerfil(novoUtilizador);

if (nossoSistema.IniciarSessao("ana@x.pt", "1234") is true) {
    novoUtilizador.AtualizarPerfil(nossoSistema, novoUtilizador, "Novo Admin Maria", "maria.alves@x.pt", "novaPass");
    novoUtilizador.MostrarPerfil(novoUtilizador);
}

if (nossoSistema.UtilizadorAutenticado is Cliente cliente) {
    EspacoDesportivo campo = nossoSistema.Espacos[0];

    Reserva reserva = cliente.CriarReserva(
        nossoSistema,
        campo,
        DateTime.Today.AddDays(1),
        new TimeSpan(18, 0, 0),
        new TimeSpan(19, 0, 0));

    if (reserva != null) {
        Console.WriteLine("Reserva " + reserva.Id + " criada com sucesso!");
    }
    cliente.MostrarReservas(nossoSistema);
}








// Espaços 
novoUtilizador.MostrarEspacos(nossoSistema);
novoUtilizador.PesquisarEspacos(nossoSistema,"Padel", "", "Disponivel", 4);
nossoSistema.AdicionarEspaco("Campo de Ténis 1", "Ténis", "Porto", 4, "Disponivel");
nossoSistema.EditarEspaco(1, "Campo de Padel A", "", "", 0, "Indisponivel");
nossoSistema.RemoverEspaco(2);

// Equipamentos 
novoUtilizador.MostrarEquipamentos(nossoSistema);
novoUtilizador.PesquisarEquipamentos(nossoSistema, "Raquete");

// MostrarPainelRelatorios 

RelatorioEstatisticas relatorio = new RelatorioEstatisticas(nossoSistema.Reservas, nossoSistema.Espacos);
relatorio.MostrarPainelRelatorios();


/*
nossoSistema.MostrarEquipamentos();
nossoSistema.PesquisarEquipamentos("Raquete");


/*
// 3. Reservas (espaço fica a null só para testar)
nossoSistema.Reservas.Add(new Reserva(1, (Cliente)cliente, null, DateTime.Today, new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), "Confirmada"));
Console.WriteLine($"Reservas da Ana (esperado 1): {nossoSistema.ObterReservasDoUtilizador(cliente).Count}");
Console.WriteLine($"Reservas do Admin (esperado 0): {nossoSistema.ObterReservasDoUtilizador(admin).Count}");
*/












    
