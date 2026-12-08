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

nossoSistema.UtilizadorAutenticado.MostrarEquipamentos(nossoSistema);

//se tiver sessão iniciada pesquisa equipamentos
if (nossoSistema.UtilizadorAutenticado != null)
{
    nossoSistema.UtilizadorAutenticado.PesquisarEquipamentos(nossoSistema, "Raquete");
}

//se tiver sessão iniciada adiciona equipamentos
if (nossoSistema.UtilizadorAutenticado != null)
{
    nossoSistema.AdicionarEquipamento("Bola de Ténis", "Bola", 30);
}

//se tiver sessão iniciada elimina equipamento
if (nossoSistema.UtilizadorAutenticado != null)
{
    nossoSistema.RemoverEquipamento(4);
}

if (nossoSistema.UtilizadorAutenticado != null)
{
    // Muda só a quantidade
    nossoSistema.EditarEquipamento(1, "", "", 15);
}

if (nossoSistema.UtilizadorAutenticado != null)
{
    // Muda só o nome
    nossoSistema.EditarEquipamento(1, "Raquete Pro de Padel", "", -1);
}

if (nossoSistema.UtilizadorAutenticado != null)
{
    // Muda nome e tipo, mantém a quantidade
    nossoSistema.EditarEquipamento(2, "Raquete Júnior", "Raquete Infantil", -1);
}


nossoSistema.UtilizadorAutenticado.MostrarEquipamentos(nossoSistema);


if (nossoSistema.UtilizadorAutenticado != null)
{
    nossoSistema.ListarUtilizadores();
}

if (nossoSistema.UtilizadorAutenticado != null)
{
    nossoSistema.ObterUtilizadorPorId(1);
} 

if (nossoSistema.UtilizadorAutenticado != null)
{
    nossoSistema.ObterUtilizadorPorId(0);
} 





/*
// 3. Reservas (espaço fica a null só para testar)
nossoSistema.Reservas.Add(new Reserva(1, (Cliente)cliente, null, DateTime.Today, new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), "Confirmada"));
Console.WriteLine($"Reservas da Ana (esperado 1): {nossoSistema.ObterReservasDoUtilizador(cliente).Count}");
Console.WriteLine($"Reservas do Admin (esperado 0): {nossoSistema.ObterReservasDoUtilizador(admin).Count}");
*/










public class Administrador : Utilizador
{
    public Administrador(int id, string nomeUtilizador, string email, string palavraPasse, string tipoDeUtilizador)
    : base(id, nomeUtilizador, email, palavraPasse, tipoDeUtilizador)
    {
    }

    public void MostrarEspacos(Sistema sistema)
    {
        sistema.MostrarEspacos();
    }

    public void PesquisarEspacos(Sistema sistema, string tipo, string localizacao,
                                 string estado, int capacidadeMinima)
    {
        sistema.PesquisarEspacos(tipo, localizacao, estado, capacidadeMinima);
    }

    public void AdicionarEspaco(Sistema sistema, string nome, string tipo, string localizacao,
                                int capacidadeMax, string estado)
    {
        sistema.AdicionarEspaco(nome, tipo, localizacao, capacidadeMax, estado);
    }

    public void RemoverEspaco(Sistema sistema, int idEspaco)
    {
        sistema.RemoverEspaco(idEspaco);
    }

    public void EditarEspaco(Sistema sistema, int idEspaco, string novoNome, string novoTipo,
                             string novaLocalizacao, int novaCapacidade, string novoEstado)
    {
        sistema.EditarEspaco(idEspaco, novoNome, novoTipo, novaLocalizacao, novaCapacidade, novoEstado);
    }
}