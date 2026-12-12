/*

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

*/

Sistema nossoSistema = new Sistema();

// ---------- Criar utilizadores ----------
Cliente ana = new Cliente(1, "Ana", "ana@email.com", "1234", "Cliente");
Cliente rui = new Cliente(2, "Rui", "rui@email.com", "1234", "Cliente");
Utilizador admin = new Utilizador(3, "Admin", "admin@email.com", "admin", "Administrador");

nossoSistema.Utilizadores.Add(ana);
nossoSistema.Utilizadores.Add(rui);
nossoSistema.Utilizadores.Add(admin);

// Dados de teste que o construtor do Sistema já cria
EspacoDesportivo campo = nossoSistema.Espacos[0]; // Id 1: Campo de Padel 1
DateTime amanha = DateTime.Today.AddDays(1);

// ---------- 1. Login ----------
Titulo("1. Login com password errada (deve falhar)");
nossoSistema.IniciarSessao("ana@email.com", "errada");

// ---------- 2. Ana cria reservas ----------
Titulo("2. Ana inicia sessão e cria reservas");
nossoSistema.IniciarSessao("ana@email.com", "1234");

if (nossoSistema.UtilizadorAutenticado is Cliente c1)
{
    Reserva r1 = nossoSistema.CriarReserva(c1, campo, amanha, new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0));
    Console.WriteLine(r1 != null ? "OK: reserva criada (esperado)" : "FALHOU");

    // Conflito: sobrepõe 10:00-11:00
    Reserva r2 = nossoSistema.CriarReserva(c1, campo, amanha, new TimeSpan(10, 30, 0), new TimeSpan(11, 30, 0));
    Console.WriteLine(r2 == null ? "OK: conflito detetado (esperado)" : "FALHOU");

    // Horas invertidas
    Reserva r3 = nossoSistema.CriarReserva(c1, campo, amanha, new TimeSpan(15, 0, 0), new TimeSpan(14, 0, 0));
    Console.WriteLine(r3 == null ? "OK: horas inválidas (esperado)" : "FALHOU");

    // Passado
    Reserva r4 = nossoSistema.CriarReserva(c1, campo, DateTime.Today.AddDays(-1), new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0));
    Console.WriteLine(r4 == null ? "OK: passado bloqueado (esperado)" : "FALHOU");

    // Reserva seguida (11:00-12:00), deve ser permitida
    Reserva r5 = nossoSistema.CriarReserva(c1, campo, amanha, new TimeSpan(11, 0, 0), new TimeSpan(12, 0, 0));
    Console.WriteLine(r5 != null ? "OK: reserva seguida permitida (esperado)" : "FALHOU");
}

// ---------- 3. Ana tenta operações de admin ----------
Titulo("3. Ana tenta operações de administrador (4 mensagens de erro esperadas)");
Console.WriteLine(">> ListarReservas");
nossoSistema.ListarReservas();
Console.WriteLine(">> AdicionarEquipamento");
nossoSistema.AdicionarEquipamento("Rede", "Rede", 5);
Console.WriteLine(">> ListarUtilizadores");
nossoSistema.ListarUtilizadores();
Console.WriteLine(">> AtualizarEstadoReserva");
nossoSistema.AtualizarEstadoReserva(1, "Cancelada");

// ---------- 4. Rui tenta mexer na reserva da Ana ----------
Titulo("4. Rui tenta cancelar/alterar a reserva da Ana (2x 'Reserva não encontrada')");
nossoSistema.TerminarSessao();
nossoSistema.IniciarSessao("rui@email.com", "1234");

if (nossoSistema.UtilizadorAutenticado is Cliente c2)
{
    Console.WriteLine(">> CancelarReserva(1)");
    nossoSistema.CancelarReserva(c2, 1); // reserva 1 é da Ana
    Console.WriteLine(">> AlterarReserva(1)");
    nossoSistema.AlterarReserva(c2, 1, amanha, new TimeSpan(16, 0, 0), new TimeSpan(17, 0, 0));
}

// ---------- 5. Rui cria a sua reserva e altera ----------
Titulo("5. Rui cria reserva (Id 3) e altera");
if (nossoSistema.UtilizadorAutenticado is Cliente c3)
{
    Reserva rr = nossoSistema.CriarReserva(c3, campo, amanha, new TimeSpan(14, 0, 0), new TimeSpan(15, 0, 0));
    Console.WriteLine(rr != null ? "OK: reserva do Rui criada, Id " + rr.Id : "FALHOU");

    if (rr != null)
    {
        Console.WriteLine(">> Alterar para horário livre (16:00-17:00)");
        nossoSistema.AlterarReserva(c3, rr.Id, amanha, new TimeSpan(16, 0, 0), new TimeSpan(17, 0, 0));

        Console.WriteLine(">> Alterar para horário ocupado pela Ana (deve falhar)");
        nossoSistema.AlterarReserva(c3, rr.Id, amanha, new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0));

        Console.WriteLine(">> Alterar para o passado (deve falhar)");
        nossoSistema.AlterarReserva(c3, rr.Id, DateTime.Today.AddDays(-1), new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0));

        Console.WriteLine(">> Alterar com horas invertidas (deve falhar)");
        nossoSistema.AlterarReserva(c3, rr.Id, amanha, new TimeSpan(18, 0, 0), new TimeSpan(17, 0, 0));
    }
}

// ---------- 6. Pesquisa de espaços (cliente) ----------
Titulo("6. Rui pesquisa espaços");
nossoSistema.MostrarEspacos();
Console.WriteLine(">> Pesquisa Padel/Lisboa (deve encontrar)");
nossoSistema.PesquisarEspacos("Padel", "Lisboa", "Disponivel", 2);
Console.WriteLine(">> Pesquisa Futebol (nenhum resultado)");
nossoSistema.PesquisarEspacos("Futebol", "", "", 0);

// ---------- 7. Rui cancela a sua reserva ----------
Titulo("7. Rui cancela a sua reserva (Id 3) duas vezes");
if (nossoSistema.UtilizadorAutenticado is Cliente c4)
{
    nossoSistema.CancelarReserva(c4, 3); // OK
    nossoSistema.CancelarReserva(c4, 3); // já cancelada
}

// ---------- 8. Admin ----------
Titulo("8. Admin inicia sessão");
nossoSistema.TerminarSessao();
nossoSistema.IniciarSessao("admin@email.com", "admin");

Titulo("8.1 Teste de conflito na reativação");
Console.WriteLine(">> Admin cancela a reserva 1 (liberta 10:00-11:00)");
nossoSistema.AtualizarEstadoReserva(1, "Cancelada");

nossoSistema.TerminarSessao();
nossoSistema.IniciarSessao("rui@email.com", "1234");
Reserva ocupa = nossoSistema.CriarReserva(rui, campo, amanha, new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0));
Console.WriteLine(ocupa != null ? "OK: horário libertado foi reutilizado (Id " + ocupa.Id + ")" : "FALHOU");

nossoSistema.TerminarSessao();
nossoSistema.IniciarSessao("admin@email.com", "admin");
Console.WriteLine(">> Reativar a reserva 1 (deve falhar por conflito)");
nossoSistema.AtualizarEstadoReserva(1, "Confirmada");

Titulo("8.2 Listar reservas e utilizadores");
nossoSistema.ListarReservas();
nossoSistema.ListarUtilizadores();

Titulo("8.2b Casos de borda");

// ---- 1. Reservar num espaço Indisponivel ----
Console.WriteLine(">> 1. Reservar num espaço Indisponivel");
EspacoDesportivo espacoInd = nossoSistema.AdicionarEspaco("Campo Fechado", "Padel", "Lisboa", 4, "Indisponivel");

nossoSistema.TerminarSessao();
nossoSistema.IniciarSessao("rui@email.com", "1234");

Reserva rInd = nossoSistema.CriarReserva(rui, espacoInd, amanha, new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0));
Console.WriteLine(rInd == null ? "OK: bloqueado (esperado)" : "FALHOU");
// Esperado: "Erro: O espaço não está disponível para reservas."

// ---- 2. Espaço que não existe no sistema ----
Console.WriteLine(">> 2. Espaço que não existe no sistema");
EspacoDesportivo espacoSolto = new EspacoDesportivo(99, "Campo Fantasma", "Padel", "Lisboa", 4, "Disponivel");

Reserva rSolto = nossoSistema.CriarReserva(rui, espacoSolto, amanha, new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0));
Console.WriteLine(rSolto == null ? "OK: bloqueado (esperado)" : "FALHOU");
// Esperado: "Erro: O espaço não existe no sistema."

// ---- 3. Null como cliente e como espaço ----
Console.WriteLine(">> 3a. Cliente null");
Reserva rNull1 = nossoSistema.CriarReserva(null, campo, amanha, new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0));
Console.WriteLine(rNull1 == null ? "OK: bloqueado (esperado)" : "FALHOU");
// Esperado: "Erro: O cliente é obrigatório."

Console.WriteLine(">> 3b. Espaço null");
Reserva rNull2 = nossoSistema.CriarReserva(rui, null, amanha, new TimeSpan(9, 0, 0), new TimeSpan(10, 0, 0));
Console.WriteLine(rNull2 == null ? "OK: bloqueado (esperado)" : "FALHOU");
// Esperado: "Erro: O espaço desportivo é obrigatório."

// ---- 4. Ciclo completo de estados (sem conflito) ----
Console.WriteLine(">> 4. Ciclo de estados numa reserva sem conflito");
Reserva rCiclo = nossoSistema.CriarReserva(rui, campo, amanha, new TimeSpan(20, 0, 0), new TimeSpan(21, 0, 0));
Console.WriteLine(rCiclo != null ? "OK: reserva criada, Id " + rCiclo.Id : "FALHOU");

nossoSistema.TerminarSessao();
nossoSistema.IniciarSessao("admin@email.com", "admin");

if (rCiclo != null)
{
    nossoSistema.AtualizarEstadoReserva(rCiclo.Id, "Cancelada");  // Confirmada -> Cancelada
    nossoSistema.AtualizarEstadoReserva(rCiclo.Id, "Confirmada"); // Cancelada -> Confirmada (sem conflito, deve passar)
    nossoSistema.AtualizarEstadoReserva(rCiclo.Id, "Cancelada");  // Confirmada -> Cancelada outra vez
    Console.WriteLine("Estado final: " + rCiclo.Estado + " (esperado: Cancelada)");
}

Titulo("8.3 Estados");
Console.WriteLine(">> Reativar a reserva 3 do Rui (deve funcionar)");
nossoSistema.AtualizarEstadoReserva(3, "Confirmada");
Console.WriteLine(">> Estado inválido");
nossoSistema.AtualizarEstadoReserva(3, "Pendente");
Console.WriteLine(">> Reserva inexistente");
nossoSistema.AtualizarEstadoReserva(99, "Confirmada");

Titulo("8.4 Equipamentos (já existem Ids 1, 2 e 3)");
nossoSistema.AdicionarEquipamento("Rede", "Rede", 5);                 // novo, Id 4
nossoSistema.AdicionarEquipamento("Rede", "Rede", 5);                 // duplicado
nossoSistema.AdicionarEquipamento("", "Bola", 5);                     // nome vazio
nossoSistema.AdicionarEquipamento("Cone", "Treino", 0);               // quantidade inválida
nossoSistema.EditarEquipamento(1, "Raquete Pro", "", -1);             // só muda o nome
nossoSistema.EditarEquipamento(1, "Raquete de Ténis", "Raquete", -1); // duplica o Id 2, deve falhar

// Associar a bola ao campo e remover: deve sair também do campo
campo.Equipamentos.Add(nossoSistema.Equipamentos[2]); // Bola de Padel (Id 3)
Console.WriteLine("Equipamentos no campo antes: " + campo.Equipamentos.Count);
nossoSistema.RemoverEquipamento(3);
Console.WriteLine("Equipamentos no campo depois: " + campo.Equipamentos.Count);

nossoSistema.RemoverEquipamento(2);  // Raquete de Ténis
nossoSistema.RemoverEquipamento(99); // não existe

Titulo("8.5 Espaços");
EspacoDesportivo novo = nossoSistema.AdicionarEspaco("Campo de Ténis 1", "Ténis", "Porto", 4, "Disponivel");
nossoSistema.AdicionarEspaco("X", "Y", "Z", 0, "Disponivel"); // capacidade inválida
nossoSistema.AdicionarEspaco("X", "Y", "Z", 2, "Aberto");     // estado inválido

if (novo != null)
{
    nossoSistema.EditarEspaco(novo.IdEspaco, "Campo de Ténis A", "", "", 6, "Indisponivel");
    nossoSistema.RemoverEspaco(novo.IdEspaco); // deve funcionar
}

Console.WriteLine(">> Remover espaço 1 (tem reservas ativas, deve falhar)");
nossoSistema.RemoverEspaco(1);

Titulo("8.6 Pesquisas de admin");
Utilizador u1 = nossoSistema.ObterUtilizadorPorId(1);
Console.WriteLine(u1 != null ? "Encontrado: " + u1.NomeUtilizador : "Não encontrado");
nossoSistema.ObterUtilizadorPorId(99);                         // não existe
nossoSistema.ObterUtilizadorPorEmail("naoexiste@email.com");   // não existe

Titulo("8.7 Relatórios e estatísticas");

// O relatório recebe as listas do sistema (por referência, ficam sempre atualizadas)
RelatorioEstatisticas relatorio = new RelatorioEstatisticas(nossoSistema.Reservas, nossoSistema.Espacos);

// ---- Total de reservas ----
int total = relatorio.ObterTotalReservas();
Console.WriteLine("Total de reservas: " + total + " (esperado: 5, conta também as canceladas)");

// ---- Reservas por espaço ----
EspacoDesportivo campoFechado = nossoSistema.Espacos[1];
Console.WriteLine("Campo de Padel 1: " + relatorio.ObterReservasPorEspaco(campo) + " (esperado: 5)");
Console.WriteLine("Campo Fechado: " + relatorio.ObterReservasPorEspaco(campoFechado) + " (esperado: 0)");

// ---- Espaço mais utilizado ----
EspacoDesportivo maisUsado = relatorio.ObterEspacoMaisUtilizado();
Console.WriteLine("Mais utilizado: " + (maisUsado != null ? maisUsado.NomeEspaco : "null") + " (esperado: Campo de Padel 1)");

// ---- Por período de datas ----
Console.WriteLine("Amanhã a amanhã: " + relatorio.ObterReservasPorPeriodoData(amanha, amanha).Count + " (esperado: 5)");
Console.WriteLine("Hoje a hoje: " + relatorio.ObterReservasPorPeriodoData(DateTime.Today, DateTime.Today).Count + " (esperado: 0)");
Console.WriteLine("Hoje a depois de amanhã: " + relatorio.ObterReservasPorPeriodoData(DateTime.Today, amanha.AddDays(1)).Count + " (esperado: 5)");
Console.WriteLine("Intervalo invertido: " + relatorio.ObterReservasPorPeriodoData(amanha, DateTime.Today).Count + " (esperado: 0)");

// ---- Por período de horas ----
Console.WriteLine("10:00-12:00: " + relatorio.ObterReservasPorPeriodoTempo(new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0)).Count + " (esperado: 3, reservas 1, 2 e 4)");
Console.WriteLine("16:00-18:00: " + relatorio.ObterReservasPorPeriodoTempo(new TimeSpan(16, 0, 0), new TimeSpan(18, 0, 0)).Count + " (esperado: 1, reserva 3)");
Console.WriteLine("00:00-08:00: " + relatorio.ObterReservasPorPeriodoTempo(new TimeSpan(0, 0, 0), new TimeSpan(8, 0, 0)).Count + " (esperado: 0)");

// ---- Listas vazias ----
RelatorioEstatisticas vazio = new RelatorioEstatisticas(new List<Reserva>(), new List<EspacoDesportivo>());
Console.WriteLine("Vazio, total: " + vazio.ObterTotalReservas() + " (esperado: 0)");
Console.WriteLine("Vazio, mais utilizado: " + (vazio.ObterEspacoMaisUtilizado() == null ? "null" : "FALHOU") + " (esperado: null)");

// ---- Relatório acompanha o sistema ----
nossoSistema.TerminarSessao();
nossoSistema.IniciarSessao("rui@email.com", "1234");
nossoSistema.CriarReserva(rui, campo, amanha, new TimeSpan(22, 0, 0), new TimeSpan(23, 0, 0));
Console.WriteLine("Total depois de nova reserva: " + relatorio.ObterTotalReservas() + " (esperado: 6)");

nossoSistema.TerminarSessao();
nossoSistema.IniciarSessao("admin@email.com", "admin");

// ---------- 9. Sem sessão ----------
Titulo("9. Sem sessão iniciada");
nossoSistema.TerminarSessao();
nossoSistema.ListarReservas(); // "Nenhum utilizador autenticado."

Console.WriteLine("\nTestes concluídos.");

// Função local (tem de ficar no fim, depois das instruções)
void Titulo(string texto)
{
    Console.WriteLine();
    Console.WriteLine("=== " + texto + " ===");
}