
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
 
 
 
 /// <summary>
/// Classe central do sistema de reservas desportivas: guarda os dados em memória,
/// gere a autenticação e as operações sobre as reservas.
/// </summary>
public class Sistema
{
 //Atributos

    /// <summary>
    /// Lista dos utilizadores registados no sistema.
    /// </summary>
    public List<Utilizador> Utilizadores { get; set; } = new List<Utilizador>();

    /// <summary>
    /// Lista dos espaços desportivos.
    /// </summary>
    public List<EspacoDesportivo> Espacos { get; set; } = new List<EspacoDesportivo>();

    /// <summary>
    /// Lista dos equipamentos.
    /// </summary>
    public List<Equipamento> Equipamentos { get; set; } = new List<Equipamento>();

    /// <summary>
    /// Lista de todas as reservas.
    /// </summary>
    public List<Reserva> Reservas { get; set; } = new List<Reserva>();


    /// <summary>
    /// Utilizador com sessão iniciada (null se ninguém estiver autenticado).
    /// </summary>
    public Utilizador UtilizadorAutenticado { get; set; } = null;


    /// <summary>
    /// Persistência :Pasta onde ficam os ficheiros JSON.(definida no construtor)
    /// </summary>
    private readonly string _pastaDados;

    /// <summary>
    /// Opções de serialização JSON (escrita indentada).
    /// </summary>
    private static readonly JsonSerializerOptions _opcoes = new JsonSerializerOptions { WriteIndented = true };
 
    
 
    /// <summary>
    /// Cria o sistema, indicando a pasta dos ficheiros de dados.
    /// </summary>
    /// 
    /// <param name="pastaDados">Pasta dos ficheiros JSON. Por omissão é "Database".</param>
 
    // Construtor: recebe a pasta onde ficam os ficheiros de dados (pasta Dados/)
    public Sistema(string pastaDados = "Database")
    {
        _pastaDados = pastaDados;
    }
 
 
 
 
 
 
 
 
 
 
 
 
    // --------------------------------------------------- Autenticação ------------------------------------------------
    
    /// <summary>
    /// Verifica se existe um utilizador autenticado.
    /// </summary>
    /// 
    /// <returns>True se houver sessão iniciada; caso contrário, false.</returns>
    public bool EstaAutenticado()
    {
        return UtilizadorAutenticado != null;
    }


    /// <summary>
    /// Termina a sessão do utilizador autenticado.
    /// </summary>
    public void TerminarSessao()
    {
        UtilizadorAutenticado = null;
    }

    /// <summary>
    /// Inicia sessão com email e palavra-passe. O email não distingue maiúsculas de minúsculas.
    /// Lança LoginInvalidoException se falhar.
    /// </summary>
    /// 
    /// <param name="email">Email do utilizador.</param>
    /// <param name="palavraPasse">Palavra-passe do utilizador.</param>
    /// <exception cref="LoginInvalidoException">Campos vazios ou credenciais incorretas.</exception>

    public void IniciarSessao(string email, string palavraPasse)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(palavraPasse))
            throw new LoginInvalidoException("Email e palavra-passe são obrigatórios.");

        foreach (Utilizador u in Utilizadores)
        {
            if (u.Email.ToLower() == email.ToLower() && u.PalavraPasse == palavraPasse)
            {
                UtilizadorAutenticado = u;
                return;
            }
        }

        throw new LoginInvalidoException("Email ou palavra-passe incorretos.");
    }

    /// <summary>
    /// Verifica se o utilizador autenticado é administrador.
    /// Lança NaoAutenticadoException se não houver sessão e AcessoNegadoException se não for administrador.
    /// </summary>
    /// 
    /// <returns>True se for administrador (caso contrário é lançada uma exceção).</returns>
    /// 
    /// <exception cref="NaoAutenticadoException">Não há sessão iniciada.</exception>
    /// <exception cref="AcessoNegadoException">O utilizador autenticado é um cliente.</exception>
 
    public bool ValidarAdministrador()
    {
        Utilizador autenticado = UtilizadorAutenticado;

        if (autenticado == null)
            throw new NaoAutenticadoException("Tem de iniciar sessão.");

        if (autenticado is Cliente)
            throw new AcessoNegadoException("Apenas o administrador pode fazer esta operação.");

        return true;
    }
 
 
 
 
 
 
 
 
 
 
 
 
 
 
    // -------------- Reservas ------------------------------------------------

     /// <summary>
    /// Cria uma reserva no estado "Pendente" e guarda os dados.
    /// </summary>
    /// 
    /// <param name="cliente">Cliente que faz a reserva.</param>
    /// <param name="espaco">Espaço desportivo a reservar.</param>
    /// <param name="dia">Dia da reserva.</param>
    /// <param name="horaInicio">Hora de início.</param>
    /// <param name="horaFim">Hora de fim, posterior à hora de início.</param>
    /// <returns>A reserva criada.</returns>
    /// 
    /// <exception cref="NaoAutenticadoException">O cliente é null.</exception>
    /// <exception cref="EspacoDesportivoException">O espaço é null ou não está disponível.</exception>
    /// <exception cref="EspacoInexistenteException">O espaço não existe no sistema.</exception>
    /// <exception cref="ReservaException">Horário inválido ou no passado.</exception>
    /// <exception cref="ConflitoHorarioException">O espaço já está reservado nesse horário.</exception>
    /// 
    /// 
    public Reserva CriarReserva(Cliente cliente, EspacoDesportivo espaco, DateTime dia,
                                TimeSpan horaInicio, TimeSpan horaFim)
    {
        if (cliente == null){
            throw new NaoAutenticadoException("Tem de iniciar sessão para reservar.");
        }
 
        if (espaco == null)
        {
            throw new EspacoDesportivoException("O espaço desportivo é obrigatório.");
        }
 
        // Verificar se o espaço existe no sistema
        bool espacoExiste = false;
        foreach (EspacoDesportivo e in Espacos)
        {
            if (e.IdEspaco == espaco.IdEspaco)
            {
                espacoExiste = true;
                break;
            }
        }
 
        if (!espacoExiste)
        {
            throw new EspacoInexistenteException("O espaço não existe no sistema.");
        }
 
        if (espaco.EstadoEspaco != "Disponivel")
        {
            throw new EspacoDesportivoException("O espaço não está disponível para reservas.");
        }
 
        if (horaFim <= horaInicio)
        {
            throw new ReservaException("A hora de fim tem de ser posterior à hora de início.");
        }
 
        if (dia.Date.Add(horaInicio) < DateTime.Now)
        {
            throw new ReservaException("Não é possível reservar no passado.");
        }
 
        // Verificar conflitos e calcular o próximo Id
        int maiorId = 0;
        foreach (Reserva r in Reservas)
        {
            if (r.Id > maiorId)
            {
                maiorId = r.Id;
            }
 
            if (r.Espaco.IdEspaco == espaco.IdEspaco &&
                r.Dia.Date == dia.Date &&
                r.Estado != "Cancelada" &&
                r.Estado != "Expirada" &&
                horaInicio < r.HoraFim &&
                horaFim > r.HoraInicio)
            {
                throw new ConflitoHorarioException("Já existe uma reserva para esse espaço nesse horário.");
            }
        }
 
        Reserva novaReserva = new Reserva(maiorId + 1, cliente, espaco, dia.Date, horaInicio, horaFim, "Pendente");
 
        Reservas.Add(novaReserva);
        GuardarDados();
        return novaReserva;
    }
 
 

    /// <summary>
    /// Obtém todas as reservas de um cliente.
    /// </summary>
    /// 
    /// <param name="cliente">Cliente cujas reservas se pretendem.</param>
    /// 
    /// <returns>Lista das reservas do cliente (vazia se não tiver nenhuma).</returns>
    /// 
    public List<Reserva> ObterReservasDoUtilizador(Cliente cliente)
    {
        List<Reserva> reservasDoUtilizador = new List<Reserva>();
 
        foreach (Reserva r in Reservas)
        {
            if (r.Cliente == cliente)
            {
                reservasDoUtilizador.Add(r);
            }
        }
 
        return reservasDoUtilizador;
    }

 
    /// <summary>
    /// Procura uma reserva pelo id, apenas entre as reservas do cliente indicado.
    /// </summary>
    /// 
    /// <param name="cliente">Cliente dono da reserva.</param>
    /// <param name="idReserva">Id da reserva.</param>
    /// 
    /// <returns>A reserva encontrada, ou null se não existir.</returns>
    /// 
    public Reserva ProcurarReservaDoCliente(Cliente cliente, int idReserva)
    {
        List<Reserva> reservasDoUtilizador = ObterReservasDoUtilizador(cliente);
 
        foreach (Reserva r in reservasDoUtilizador)
        {
            if (r.Id == idReserva)
            {
                return r;
            }
        }
        return null;
    }

    /// <summary>
    /// Cancela uma reserva "Pendente" ou "Confirmada" do cliente e guarda os dados.
    /// </summary>
    /// 
    /// <param name="cliente">Cliente dono da reserva.</param>
    /// <param name="idReserva">Id da reserva a cancelar.</param>
    /// 
    /// <returns>True se a reserva for cancelada.</returns>
    /// 
    /// <exception cref="ReservaNaoEncontradaException">O cliente não tem uma reserva com esse id.</    exception>
    /// <exception cref="ReservaException">O estado da reserva não permite cancelar.</exception>
    /// 
    public bool CancelarReserva(Cliente cliente, int idReserva)
    {
        Reserva reserva = ProcurarReservaDoCliente(cliente, idReserva);
 
        if (reserva == null)
        {
            throw new ReservaNaoEncontradaException("Reserva não encontrada.");
        }
 
        if (reserva.Estado == "Cancelada")
        {
            throw new ReservaException("Essa reserva já está cancelada.");
        }
        else if (reserva.Estado != "Pendente" && reserva.Estado != "Confirmada")
        {
            throw new ReservaException("Esta reserva já não pode ser cancelada (estado: " + reserva.Estado + ").");
        }
        else
        {
            reserva.Estado = "Cancelada";
        }
 
        GuardarDados();
        return true;
    }


    /// <summary>
    /// Altera o dia e o horário de uma reserva "Pendente" ou "Confirmada".
    /// Altera a reserva. Lança uma exceção se não for possível (devolve sempre null).
    /// Uma reserva "Confirmada" volta a "Pendente".
    /// </summary>
    /// 
    /// <param name="idReserva">Id da reserva a alterar.</param>
    /// <param name="utilizador">Utilizador que pede a alteração (o dono ou um administrador).</param>
    /// <param name="novoDia">Novo dia.</param>
    /// <param name="novaHoraInicio">Nova hora de início.</param>
    /// <param name="novaHoraFim">Nova hora de fim.</param>
    /// 
    /// <returns>Devolve sempre null; os erros são indicados por exceções.</returns>
    /// 
    /// <exception cref="NaoAutenticadoException">O utilizador é null.</exception>
    /// <exception cref="ReservaNaoEncontradaException">A reserva não existe.</exception>
    /// <exception cref="ReservaException">Reserva de outro cliente, estado inválido ou horário inválido.</exception>
    /// <exception cref="ConflitoHorarioException">O espaço já está reservado nesse horário.</exception>
 
    
    public string AlterarReserva(int idReserva, Utilizador utilizador, DateTime novoDia,
                                 TimeSpan novaHoraInicio, TimeSpan novaHoraFim)
    {
        // utilizador autenticado
        if (utilizador == null)
            throw new NaoAutenticadoException("Tem de iniciar sessão.");
 
        //a reserva existe
        Reserva reserva = null;
        foreach (Reserva r in Reservas)
        {
            if (r.Id == idReserva)
            {
                reserva = r;
                break;
            }
        }
        if (reserva == null)
            throw new ReservaNaoEncontradaException("Reserva não encontrada.");
 
        //pertence ao utilizador (ou é admin)
        if (utilizador is Cliente && reserva.Cliente.Id != utilizador.Id)
            throw new ReservaException("Só pode alterar as suas reservas.");
 
        // só Pendente ou Confirmada
        if (reserva.Estado != "Pendente" && reserva.Estado != "Confirmada")
            throw new ReservaException("Esta reserva já não pode ser alterada (estado: " + reserva.Estado + ").");
 
        // fim depois do início e não no passado
        if (novaHoraFim <= novaHoraInicio)
            throw new ReservaException("A hora de fim tem de ser posterior à hora de início.");
 
        if (novoDia.Date.Add(novaHoraInicio) < DateTime.Now)
            throw new ReservaException("Não é possível reservar no passado.");
 
        // sobreposição, ignorando a própria reserva, as canceladas e as expiradas
        foreach (Reserva outra in Reservas)
        {
            if (outra.Id == reserva.Id) continue;
            if (outra.Espaco.IdEspaco != reserva.Espaco.IdEspaco) continue;
            if (outra.Estado == "Cancelada" || outra.Estado == "Expirada") continue;
            if (outra.Dia.Date != novoDia.Date) continue;
 
            if (novaHoraInicio < outra.HoraFim && novaHoraFim > outra.HoraInicio)
                throw new ConflitoHorarioException("O espaço já está reservado nesse horário.");
        }
 
        reserva.Dia = novoDia.Date;
        reserva.HoraInicio = novaHoraInicio;
        reserva.HoraFim = novaHoraFim;
 
        // uma reserva Confirmada que foi alterada volta a Pendente (sugestão)
        if (reserva.Estado == "Confirmada")
            reserva.Estado = "Pendente";
 
        GuardarDados();   
        return null;
    }


     /// <summary>
    /// Permite ao administrador confirmar ou cancelar uma reserva.
    /// Atualizar Estado Reserva
    /// </summary>
    /// 
    /// <param name="idReserva">Id da reserva.</param>
    /// <param name="novoEstado">Novo estado: "Confirmada" ou "Cancelada".</param>
    /// 
    /// <returns>True se o estado for atualizado.</returns>
    /// 
    /// <exception cref="NaoAutenticadoException">Não há sessão iniciada.</exception>
    /// <exception cref="AcessoNegadoException">O utilizador não é administrador.</exception>
    /// <exception cref="ReservaNaoEncontradaException">A reserva não existe.</exception>
    /// <exception cref="ReservaException">Estado inválido ou alteração não permitida.</exception>
    /// <exception cref="ConflitoHorarioException">Ao reconfirmar, o horário já está ocupado.</exception>
 
    public bool AtualizarEstadoReserva(int idReserva, string novoEstado)
    {
        // Só o administrador pode atualizar o estado da reserva
        ValidarAdministrador();
 
        if (novoEstado != "Confirmada" && novoEstado != "Cancelada")
        {
            throw new ReservaException("Estado inválido. Use \"Confirmada\" ou \"Cancelada\".");
        }
 
        Reserva reserva = ObterReservaPorId(idReserva);
 
        if (reserva == null)
        {
            throw new ReservaNaoEncontradaException("Reserva não encontrada.");
        }
 
        if (reserva.Estado == "Concluída" || reserva.Estado == "Expirada")
        {
            throw new ReservaException("Não é possível alterar uma reserva " + reserva.Estado + ".");
        }
 
        if (reserva.Estado == novoEstado)
        {
            throw new ReservaException("A reserva já está no estado " + novoEstado + ".");
        }
 
        // Ao voltar a confirmar uma reserva cancelada, o horário pode já estar ocupado
        if (reserva.Estado == "Cancelada" && novoEstado == "Confirmada")
        {
            foreach (Reserva r in Reservas)
            {
                if (r.Id != reserva.Id
                    && r.Espaco == reserva.Espaco
                    && r.Estado != "Cancelada"
                    && r.Estado != "Expirada"
                    && r.Dia.Date == reserva.Dia.Date
                    && reserva.HoraInicio < r.HoraFim
                    && reserva.HoraFim > r.HoraInicio)
                {
                    throw new ConflitoHorarioException("Não é possível confirmar: o espaço já está reservado nesse horário.");
                }
            }
        }
 
        reserva.Estado = novoEstado;
        Console.WriteLine("Estado da reserva nº " + reserva.Id + " atualizado para " + novoEstado + ".");
        GuardarDados();
        return true;
    }

    /// <summary>
    /// Atualiza as reservas já terminadas: "Confirmada" passa a "Concluída"
    /// e "Pendente" passa a "Expirada". Guarda os dados se houver alterações.
    /// </summary>
    public void AtualizarEstadosReservas()
    {
        bool mudou = false;
        foreach (Reserva r in Reservas)
        {
            if (r.Dia.Date + r.HoraFim > DateTime.Now) continue;
            if (r.Estado == "Confirmada") { r.Estado = "Concluída"; mudou = true; }
            else if (r.Estado == "Pendente") { r.Estado = "Expirada"; mudou = true; }
        }
        if (mudou) GuardarDados();
    }

    /// <summary>
    /// Atualiza os estados e mostra todas as reservas na consola (só administrador).
    ///  Listar Reservas
    /// </summary>
    /// 
    /// <exception cref="NaoAutenticadoException">Não há sessão iniciada.</exception>
    /// <exception cref="AcessoNegadoException">O utilizador não é administrador.</exception>

    public void ListarReservas()
    {
        AtualizarEstadosReservas();

        // Só o administrador pode listar todas as reservas
        ValidarAdministrador();
 
        foreach (Reserva r in Reservas)
        {
            MostrarReserva(r);
        }
    }
 
    /// <summary>
    /// Mostra na consola os dados de uma reserva.
    /// </summary>
    /// 
    /// <param name="r">Reserva a mostrar.</param>
    public void MostrarReserva(Reserva r)
    {
        Console.WriteLine("Reserva nº " + r.Id);
        Console.WriteLine("Cliente: " + r.Cliente.NomeUtilizador);
        Console.WriteLine("Espaço: " + r.Espaco.NomeEspaco + " (" + r.Espaco.TipoEspaco + ")");
        Console.WriteLine("Local: " + r.Espaco.LocalizacaoEspaco);
        Console.WriteLine("Dia: " + r.Dia.ToString("dd/MM/yyyy"));
        Console.WriteLine("Horário: " + r.HoraInicio.ToString(@"hh\:mm") + " - " + r.HoraFim.ToString(@"hh\:mm"));
        Console.WriteLine("Estado: " + r.Estado);
        Console.WriteLine("-----------------------------");
    }
 
    /// <summary>
    /// Procura uma reserva pelo id (só administrador).
    /// </summary>
    /// 
    /// <param name="idReserva">Id da reserva.</param>
    /// 
    /// <returns>A reserva encontrada, ou null se não existir.</returns>
    /// 
    /// <exception cref="NaoAutenticadoException">Não há sessão iniciada.</exception>
    /// <exception cref="AcessoNegadoException">O utilizador não é administrador.</exception>
    public Reserva ObterReservaPorId(int idReserva)
    {
        //só o administrador pode obter reservas de um espaço
        ValidarAdministrador();
        
        foreach (Reserva r in Reservas)
        {
            if (r.Id == idReserva)
            {
                return r;
            }
        }
        return null;
    }
 
    /// <summary>
    /// Obtém as reservas de um espaço desportivo (só administrador).
    /// </summary>
    /// 
    /// <param name="espaco">Espaço desportivo a consultar.</param>
    /// 
    /// <returns>Lista das reservas desse espaço (vazia se não houver).</returns>
    /// 
    /// <exception cref="NaoAutenticadoException">Não há sessão iniciada.</exception>
    /// <exception cref="AcessoNegadoException">O utilizador não é administrador.</exception>
    public List<Reserva> ObterReservasEspaco(EspacoDesportivo espaco)
    {
        // Só o administrador pode obter reservas de um espaço
        ValidarAdministrador();
 
        List<Reserva> listaReservasEspacos = new List<Reserva>();
 
        foreach (Reserva r in Reservas)
        {
            if (r.Espaco == espaco)
            {
                listaReservasEspacos.Add(r);
            }
        }
        return listaReservasEspacos;
    }
 
 
 
 

 
 
 
    
 
    // --------------------------------------------------- Equipamentos ------------------------------------------------

    /// <summary>
    /// Adiciona um novo equipamento à lista geral e guarda os dados.
    /// Apenas o administrador pode executar esta operação.
    /// </summary>
    /// 
    /// <param name="nome">Nome do equipamento.</param>
    /// <param name="tipo">Tipo do equipamento.</param>
    /// <param name="quantidade">Quantidade do equipamento (superior a zero).</param>
    /// 
    /// <exception cref="EquipamentoException">
    /// Lançada se o nome ou o tipo estiverem vazios, se a quantidade não for superior a zero
    /// ou se já existir um equipamento com o mesmo nome e tipo.
    /// </exception>
    
    public void AdicionarEquipamento(string nome, string tipo, int quantidade)
    {
        // Só o administrador pode adicionar
        ValidarAdministrador();
 
        //Validar os dados
        if (nome == null || nome.Trim() == "")
        {
            throw new EquipamentoException("O nome do equipamento é obrigatório.");
        }
 
        if (tipo == null || tipo.Trim() == "")
        {
            throw new EquipamentoException("O tipo do equipamento é obrigatório.");
        }
 
        if (quantidade <= 0)
        {
            throw new EquipamentoException("A quantidade do equipamento tem de ser superior a zero.");
        }
 
        //Evitar duplicados (mesmo nome e tipo)
        foreach (Equipamento e in Equipamentos)
        {
            if (e.NomeEquipamento.ToLower() == nome.ToLower() &&
                e.TipoEquipamento.ToLower() == tipo.ToLower())
            {
                throw new EquipamentoException("Já existe um equipamento com esse nome e tipo.");
            }
        }
 
        //Gerar um novo Id (maior Id existente + 1)
        int novoId = 1;
        foreach (Equipamento e in Equipamentos)
        {
            if (e.IdEquipamento >= novoId)
            {
                novoId = e.IdEquipamento + 1;
            }
        }
 
        // Criar e guardar
        Equipamento novoEquip = new Equipamento(novoId, nome, tipo, quantidade);
        Equipamentos.Add(novoEquip);
 
        Console.WriteLine("Equipamento adicionado com sucesso! Id: " + novoId);
        GuardarDados();
        //Console.WriteLine(novoEquip.IdEquipamento + "," + novoEquip.NomeEquipamento + "," + novoEquip.TipoEquipamento + "," + novoEquip.QuantidadeDisponivel );
    }


    /// <summary>
    /// Remove um equipamento da lista geral e de todos os espaços desportivos
    /// a que esteja associado, e guarda os dados.
    /// Apenas o administrador pode executar esta operação.
    /// </summary>
    /// 
    /// <param name="idEquipamento">Id do equipamento a remover.</param>
    /// 
    /// <exception cref="EquipamentoInexistenteException">
    /// Lançada se não existir nenhum equipamento com o Id indicado.
    /// </exception>

 
    public void RemoverEquipamento(int idEquipamento)
    {
        // Só o administrador pode remover
        ValidarAdministrador();
 
        // Procurar o equipamento pelo Id
        Equipamento encontrado = null;
 
        foreach (Equipamento e in Equipamentos)
        {
            if (e.IdEquipamento == idEquipamento)
            {
                encontrado = e;
                break;
            }
        }
 
        if (encontrado == null)
        {
            throw new EquipamentoInexistenteException("Não existe nenhum equipamento com o Id " + idEquipamento + ".");
        }
 
        // Remover da lista geral
        Equipamentos.Remove(encontrado);
 
        // Remover também dos espaços desportivos que o tenham associado
        foreach (EspacoDesportivo espaco in Espacos)
        {
            espaco.Equipamentos.Remove(encontrado);
        }
 
        Console.WriteLine("Equipamento \"" + encontrado.NomeEquipamento + "\" removido com sucesso!");
        GuardarDados();
    }




    /// <summary>
    /// Edita os dados de um equipamento existente e guarda as alterações.
    /// Os campos de texto vazios mantêm o valor anterior.
    /// Apenas o administrador pode executar esta operação.
    /// </summary>
    /// 
    /// <param name="idEquipamento">Id do equipamento a editar.</param>
    /// <param name="novoNome">Novo nome, ou vazio para manter o atual.</param>
    /// <param name="novoTipo">Novo tipo, ou vazio para manter o atual.</param>
    /// <param name="novaQuantidade">Nova quantidade (zero ou superior), ou -1 para manter a atual.</param>
    /// 
    /// <exception cref="EquipamentoInexistenteException">
    /// Lançada se não existir nenhum equipamento com o Id indicado.
    /// </exception>
    /// <exception cref="EquipamentoException">
    /// Lançada se a quantidade for negativa (diferente de -1) ou se já existir
    /// outro equipamento com o mesmo nome e tipo.
    /// </exception>
 
 
    public void EditarEquipamento(int idEquipamento, string novoNome, string novoTipo, int novaQuantidade)
    {
        // Só o administrador pode editar
        ValidarAdministrador();
 
        // Procurar o equipamento pelo Id
        Equipamento encontrado = null;
 
        foreach (Equipamento e in Equipamentos)
        {
            if (e.IdEquipamento == idEquipamento)
            {
                encontrado = e;
                break;
            }
        }
 
        if (encontrado == null)
        {
            throw new EquipamentoInexistenteException("Não existe nenhum equipamento com o Id " + idEquipamento + ".");
        }
 
        // Se o campo vier vazio, mantém o valor anterior
        string nomeFinal = encontrado.NomeEquipamento;
        string tipoFinal = encontrado.TipoEquipamento;
        int quantidadeFinal = encontrado.QuantidadeDisponivel;
 
        if (!string.IsNullOrWhiteSpace(novoNome))
        {
            nomeFinal = novoNome;
        }
 
        if (!string.IsNullOrWhiteSpace(novoTipo))
        {
            tipoFinal = novoTipo;
        }
 
        if (novaQuantidade != -1)
        {
            if (novaQuantidade < 0)
            {
                throw new EquipamentoException("A quantidade não pode ser negativa.");
            }
            quantidadeFinal = novaQuantidade;
        }
 
        // Evitar duplicados (outro equipamento com o mesmo nome e tipo)
        foreach (Equipamento e in Equipamentos)
        {
            if (e.IdEquipamento != idEquipamento &&
                e.NomeEquipamento.ToLower() == nomeFinal.ToLower() &&
                e.TipoEquipamento.ToLower() == tipoFinal.ToLower())
            {
                throw new EquipamentoException("Já existe outro equipamento com esse nome e tipo.");
            }
        }
 
        // Aplicar as alterações (só depois de tudo validado)
        encontrado.NomeEquipamento = nomeFinal;
        encontrado.TipoEquipamento = tipoFinal;
        encontrado.QuantidadeDisponivel = quantidadeFinal;
 
        Console.WriteLine("Equipamento editado com sucesso!");
        GuardarDados();
    }



    /// <summary>
    /// Associa um equipamento a um espaço desportivo e guarda os dados.
    /// Apenas o administrador pode executar esta operação.
    /// </summary>
    /// 
    /// <param name="idEspaco">Id do espaço desportivo.</param>
    /// <param name="idEquipamento">Id do equipamento a associar.</param>
    /// 
    /// <returns>True se a associação for efetuada; em caso de erro é lançada uma exceção.</returns>
    /// 
    /// <exception cref="EspacoInexistenteException">
    /// Lançada se o espaço não for encontrado.
    /// </exception>
    /// 
    /// <exception cref="EquipamentoInexistenteException">
    /// Lançada se o equipamento não for encontrado.
    /// </exception>
    /// 
    /// <exception cref="EspacoDesportivoException">
    /// Lançada se o equipamento já estiver associado ao espaço.
    /// </exception>
 
    public bool AssociarEquipamentoAEspaco(int idEspaco, int idEquipamento)
    {
        // Só o administrador pode associar
        ValidarAdministrador();
 
        EspacoDesportivo espaco = ObterEspacoPorId(idEspaco);
        if (espaco == null)
        {
            throw new EspacoInexistenteException("Espaço não encontrado.");
        }
 
        Equipamento equipamento = null;
        foreach (Equipamento e in Equipamentos)
        {
            if (e.IdEquipamento == idEquipamento)
            {
                equipamento = e;
                break;
            }
        }
 
        if (equipamento == null)
        {
            throw new EquipamentoInexistenteException("Equipamento não encontrado.");
        }
 
        // Evitar associar duas vezes o mesmo equipamento
        if (espaco.Equipamentos.Contains(equipamento))
        {
            throw new EspacoDesportivoException("Esse equipamento já está associado a este espaço.");
        }
 
        espaco.Equipamentos.Add(equipamento);
        Console.WriteLine("Equipamento associado ao espaço com sucesso.");
        GuardarDados();
        return true;
    }


    /// <summary>
    /// Desassocia um equipamento de um espaço desportivo e guarda os dados.
    /// O equipamento continua a existir na lista geral.
    /// Apenas o administrador pode executar esta operação.
    /// </summary>
    /// 
    /// <param name="idEspaco">Id do espaço desportivo.</param>
    /// <param name="idEquipamento">Id do equipamento a desassociar.</param>
    /// 
    /// <returns>True se a desassociação for efetuada; em caso de erro é lançada uma exceção.</returns>
    /// 
    /// <exception cref="EspacoInexistenteException">
    /// Lançada se o espaço não for encontrado.
    /// </exception>
    /// 
    /// <exception cref="EquipamentoInexistenteException">
    /// Lançada se o equipamento não estiver associado ao espaço.
    /// </exception>
 
    public bool DesassociarEquipamentoDeEspaco(int idEspaco, int idEquipamento)
    {
        // Só o administrador pode desassociar
        ValidarAdministrador();
 
        EspacoDesportivo espaco = ObterEspacoPorId(idEspaco);
        if (espaco == null)
        {
            throw new EspacoInexistenteException("Espaço não encontrado.");
        }
 
        Equipamento equipamento = null;
        foreach (Equipamento e in espaco.Equipamentos)
        {
            if (e.IdEquipamento == idEquipamento)
            {
                equipamento = e;
                break;
            }
        }
 
        if (equipamento == null)
        {
            throw new EquipamentoInexistenteException("Esse equipamento não está associado a este espaço.");
        }
 
        espaco.Equipamentos.Remove(equipamento);
        Console.WriteLine("Equipamento desassociado do espaço com sucesso.");
        GuardarDados();
        return true;
    }
 
 
 
 
 
 
 
 
 
 
 
 
 
 
 
    
    // --------------------------------------------------- Gerir Utilizadores ------------------------------------------------

    /// <summary>
    /// Mostra na consola todos os utilizadores registados, sem a palavra-passe.
    /// Apenas o administrador pode executar esta operação.
    /// </summary>
    public void ListarUtilizadores()
    {
        // Só o administrador pode listar
        ValidarAdministrador();
 
        // Verificar se existem utilizadores
        if (Utilizadores.Count == 0)
        {
            Console.WriteLine("Não existem utilizadores registados.");
            return;
        }
 
        // Mostrar todos (sem a palavra-passe)
        Console.WriteLine("----- Lista de Utilizadores -----");
 
        foreach (Utilizador u in Utilizadores)
        {
            Console.WriteLine("Id: " + u.Id);
            Console.WriteLine("Nome: " + u.NomeUtilizador);
            Console.WriteLine("Email: " + u.Email);
            Console.WriteLine("Tipo: " + u.TipoDeUtilizador);
            Console.WriteLine("---------------------------------");
        }
    }


    /// <summary>
    /// Procura um utilizador pelo Id.
    /// Apenas o administrador pode executar esta operação.
    /// </summary>
    /// <param name="id">Id do utilizador a procurar.</param>
    /// <returns>O utilizador encontrado, ou null se não existir.</returns>
 
    public Utilizador ObterUtilizadorPorId(int id)
    {
        // Só o administrador pode pesquisar
        ValidarAdministrador();
 
        // Procurar pelo Id
        foreach (Utilizador u in Utilizadores)
        {
            if (u.Id == id)
            {
                return u;
            }
        }
        return null;
    }

    /// <summary>
    /// Procura um utilizador pelo email (distingue maiúsculas de minúsculas).
    /// Apenas o administrador pode executar esta operação.
    /// </summary>
    /// <param name="email">Email do utilizador a procurar.</param>
    /// <returns>O utilizador encontrado, ou null se não existir.</returns>
 
    public Utilizador ObterUtilizadorPorEmail(string email)
    {
        // Só o administrador pode pesquisar
        ValidarAdministrador();
 
        // Procurar pelo Email
        foreach (Utilizador u in Utilizadores)
        {
            if (u.Email == email)
            {
                return u;
            }
        }
        return null;
    }
 
 
 
    /// <summary>
    /// Remove um utilizador, cancela as suas reservas futuras pendentes ou confirmadas
    /// e guarda os dados. As reservas passadas e concluídas não são alteradas.
    /// </summary>
    /// 
    /// <remarks>
    /// As reservas guardam o nome e o email do cliente, por isso continuam a funcionar
    /// depois de o cliente ser removido (ver CarregarDados).
    /// </remarks>
    /// 
    /// <param name="id">Id do utilizador a remover.</param>
    /// 
    /// <returns>Null quando a remoção é bem-sucedida.</returns>
    /// <exception cref="UtilizadorException">
    /// Lançada se o utilizador não for encontrado, se tiver a sessão ativa
    /// ou se for o último administrador.
    /// </exception>
    /// 
    /// 
    public string RemoverUtilizador(int id)
    {
        // 1. Procurar o utilizador
        Utilizador alvo = null;
        foreach (Utilizador u in Utilizadores)
        {
            if (u.Id == id)
            {
                alvo = u;
                break;
            }
        }

        if (alvo == null)
            throw new UtilizadorException("Utilizador não encontrado.");

        // Remove um utilizador. Lança UtilizadorException se não for possível.
        if (UtilizadorAutenticado != null && UtilizadorAutenticado.Id == id)
            throw new UtilizadorException("Não pode remover o utilizador com sessão ativa.");

        // 3. Não remover o último administrador
        if (alvo.TipoDeUtilizador == "admin")
        {
            int totalAdmins = 0;
            foreach (Utilizador u in Utilizadores)
            {
                if (u.TipoDeUtilizador == "admin")
                    totalAdmins++;
            }

            if (totalAdmins <= 1)
                throw new UtilizadorException("Não pode remover o último administrador.");
        }

        // 4. Reservas: cancelar as pendentes e confirmadas futuras.
        //    As concluídas (e as passadas) ficam, para os relatórios não mudarem.
        DateTime agora = DateTime.Now;

        foreach (Reserva r in Reservas)
        {
            if (r.Cliente == null || r.Cliente.Id != id)
                continue;

            bool futura = r.Dia.Date + r.HoraInicio > agora;
            bool ativa = r.Estado == "Pendente" || r.Estado == "Confirmada";

            if (ativa && futura)
            {
                r.Estado = "Cancelada";
            }
        }

        // 5. Remover da lista e guardar
        Utilizadores.Remove(alvo);
        GuardarDados();
        return null;
    }
 
    // Nota: as reservas guardam o nome e o email do cliente, por isso continuam a funcionar depois de o cliente ser removido (ver CarregarDados).
 
 
 
    // -------------------- Espaços -------------------------------------------------------------


    /// <summary>
    /// Obtém um espaço desportivo pelo Id.
    /// Apenas o administrador pode executar esta operação.
    /// </summary>
    /// 
    /// <param name="idEspaco">Id do espaço a procurar.</param>
    /// 
    /// <returns>O espaço encontrado, ou null se não existir.</returns>
    // Obter Espaço Por Id

    public EspacoDesportivo ObterEspacoPorId(int idEspaco)
    {
        // Só o administrador pode obter espaços
        ValidarAdministrador();
 
        foreach (EspacoDesportivo e in Espacos)
        {
            if (e.IdEspaco == idEspaco)
            {
                return e;
            }
        }
        return null;
    }
 
    


    /// <summary>
    /// Mostra na consola a lista de todos os espaços registados.
    /// Disponível para administradores e clientes.
    /// </summary>
    /// 
    
    // admin, cliente: mostrar lista de espaços
    public void MostrarEspacos()
    {
        if (Espacos.Count == 0)
        {
            Console.WriteLine("Não existem espaços registados.");
            return;
        }
 
        Console.WriteLine("----- Lista de Espaços -----");
 
        foreach (EspacoDesportivo e in Espacos)
        {
            MostrarEspaco(e);
        }
    }


    /// <summary>
    /// Método auxiliar que mostra na consola os dados de um espaço.
    /// </summary>
    /// <param name="e">Espaço a mostrar.</param>
 
    public void MostrarEspaco(EspacoDesportivo e)
    {
        Console.WriteLine("Id: " + e.IdEspaco);
        Console.WriteLine("Nome: " + e.NomeEspaco);
        Console.WriteLine("Tipo: " + e.TipoEspaco);
        Console.WriteLine("Localização: " + e.LocalizacaoEspaco);
        Console.WriteLine("Capacidade máxima: " + e.CapacidadeMax);
        Console.WriteLine("Estado: " + e.EstadoEspaco);
        Console.WriteLine("---------------------------------");
    }


     /// <summary>
    /// Pesquisa espaços com filtros e mostra os resultados na consola.
    /// Um filtro vazio ou null é ignorado. Não distingue maiúsculas de minúsculas.
    /// Disponível para administradores e clientes.
    /// </summary>
    /// 
    /// <param name="tipo">Tipo de espaço (correspondência exata).</param>
    /// <param name="localizacao">Localização, ou parte dela.</param>
    /// <param name="estado">Estado do espaço (correspondência exata).</param>
 
    // admin, cliente: pesquisar com filtros
    // Qualquer filtro pode ficar vazio ("") ou null para ser ignorado.
    // capacidadeMinima = 0 ignora o filtro.
    public void PesquisarEspacos(string tipo, string localizacao, string estado)
    {
        bool encontrou = false;
 
        Console.WriteLine("----- Resultado da Pesquisa -----");
 
        foreach (EspacoDesportivo e in Espacos)
        {
            bool corresponde = true;
 
            if (!string.IsNullOrEmpty(tipo) &&
                e.TipoEspaco.ToLower() != tipo.ToLower())
            {
                corresponde = false;
            }
 
            if (!string.IsNullOrEmpty(localizacao) &&
                !e.LocalizacaoEspaco.ToLower().Contains(localizacao.ToLower()))
            {
                corresponde = false;
            }
 
            if (!string.IsNullOrEmpty(estado) &&
                e.EstadoEspaco.ToLower() != estado.ToLower())
            {
                corresponde = false;
            }
 
            if (corresponde)
            {
                encontrou = true;
                MostrarEspaco(e);
            }
        }
 
        if (!encontrou)
        {
            Console.WriteLine("Nenhum espaço encontrado com esses filtros.");
        }
    }


    /// <summary>
    /// Procura um espaço pelo Id, sem verificar permissões.(devolve null se não existir)
    /// </summary>
    /// <param name="id">Id do espaço a procurar.</param>
    /// <returns>O espaço encontrado, ou null se não existir.</returns>

    public EspacoDesportivo ObterEspacoPorID(int id)
    {
        foreach (EspacoDesportivo e in Espacos)
        {
            if (e.IdEspaco == id)
            {
                return e;
            }
        }
        return null;
    }




    /// <summary>
    /// Adiciona um novo espaço desportivo, com Id atribuído automaticamente, e guarda os dados.
    /// Apenas o administrador pode executar esta operação.
    /// </summary>
    /// 
    /// <param name="nome">Nome do espaço.</param>
    /// <param name="tipo">Tipo do espaço.</param>
    /// <param name="localizacao">Localização do espaço.</param>
    /// <param name="capacidadeMax">Capacidade máxima (superior a zero).</param>
    /// <param name="estado">"Disponivel" ou "Indisponivel".</param>
    /// 
    /// <returns>O espaço criado.</returns>
    /// 
    /// <exception cref="DadosInvalidosException">
    /// Lançada se o nome, o tipo ou a localização estiverem vazios, se a capacidade
    /// não for superior a zero ou se o estado for inválido.
    /// </exception>
 
    // admin: adicionar espaço (o Id é atribuído automaticamente)
    public EspacoDesportivo AdicionarEspaco(string nome, string tipo, string localizacao,
                                            int capacidadeMax, string estado)
    {
        // Só o administrador pode criar espaços
        ValidarAdministrador();
 
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(tipo) ||
            string.IsNullOrWhiteSpace(localizacao))
            throw new DadosInvalidosException("Nome, tipo e localização são obrigatórios.");

        if (capacidadeMax <= 0)
            throw new DadosInvalidosException("A capacidade máxima tem de ser maior que zero.");

        if (estado != "Disponivel" && estado != "Indisponivel")
            throw new DadosInvalidosException("O estado tem de ser \"Disponivel\" ou \"Indisponivel\".");
 
        // Calcular o próximo Id
        int maiorId = 0;
        foreach (EspacoDesportivo e in Espacos)
        {
            if (e.IdEspaco > maiorId)
            {
                maiorId = e.IdEspaco;
            }
        }
 
        EspacoDesportivo novoEspaco = new EspacoDesportivo(maiorId + 1, nome, tipo, localizacao, capacidadeMax, estado);
        Espacos.Add(novoEspaco);
 
        Console.WriteLine("Espaço adicionado com sucesso (Id " + novoEspaco.IdEspaco + ").");
        GuardarDados();
        return novoEspaco;
    }
 
    /// <summary>
    /// Remove um espaço desportivo e guarda os dados.
    /// Um espaço com qualquer reserva não cancelada não pode ser removido.
    /// Apenas o administrador pode executar esta operação.
    /// </summary>
    /// 
    /// <param name="idEspaco">Id do espaço a remover.</param>
    /// 
    /// <returns>True se o espaço for removido; em caso de erro é lançada uma exceção.</returns>
    /// 
    /// <exception cref="EspacoInexistenteException">
    /// Lançada se o espaço não for encontrado.
    /// </exception>
    /// 
    /// <exception cref="EspacoDesportivoException">
    /// Lançada se o espaço tiver reservas não canceladas.
    /// </exception>
  

    public bool RemoverEspaco(int idEspaco)
    {
        // Só o administrador pode remover espaços
        ValidarAdministrador();
 
        EspacoDesportivo espaco = ObterEspacoPorId(idEspaco);
 
        if (espaco == null)
        {
            throw new EspacoInexistenteException("Espaço não encontrado.");

        }
 
        // Não remover se tiver reservas ativas
        foreach (Reserva r in Reservas)
        {
            if (r.Espaco.IdEspaco == idEspaco && r.Estado != "Cancelada")
            {
                throw new EspacoDesportivoException("Não é possível remover um espaço com reservas ativas.");
            }
        }
 
        Espacos.Remove(espaco);
        Console.WriteLine("Espaço removido com sucesso.");
        GuardarDados();
        return true;
    }
 
    /// <summary>
    /// Edita um espaço desportivo existente e guarda os dados.
    /// Para não alterar um campo, usar texto vazio ou null, ou capacidade 0.
    /// Apenas o administrador pode executar esta operação.
    /// </summary>
    /// 
    /// <param name="idEspaco">Id do espaço a editar.</param>
    /// <param name="novoNome">Novo nome.</param>
    /// <param name="novoTipo">Novo tipo.</param>
    /// <param name="novaLocalizacao">Nova localização.</param>
    /// <param name="novaCapacidade">Nova capacidade máxima.</param>
    /// <param name="novoEstado">"Disponivel" ou "Indisponivel".</param>
    /// 
    /// <exception cref="EspacoInexistenteException">
    /// Lançada se o espaço não for encontrado.
    /// </exception>
    /// 
    /// <exception cref="DadosInvalidosException">
    /// Lançada se o estado for inválido ou a capacidade for negativa.
    /// </exception>
    /// 

    public void EditarEspaco(int idEspaco, string novoNome, string novoTipo,
                            string novaLocalizacao, int novaCapacidade, string novoEstado)
    {
        // Só o administrador pode editar espaços
        ValidarAdministrador();
 
        EspacoDesportivo espaco = ObterEspacoPorId(idEspaco);
 
        if (espaco == null)
        {
            throw new EspacoInexistenteException("Espaço não encontrado.");
        }
 
        if (!string.IsNullOrEmpty(novoEstado) &&
            novoEstado != "Disponivel" && novoEstado != "Indisponivel")
            throw new DadosInvalidosException("O estado tem de ser \"Disponivel\" ou \"Indisponivel\".");

        if (novaCapacidade < 0)
            throw new DadosInvalidosException("A capacidade não pode ser negativa.");
 
        if (!string.IsNullOrEmpty(novoNome))
        {
            espaco.NomeEspaco = novoNome;
        }
 
        if (!string.IsNullOrEmpty(novoTipo))
        {
            espaco.TipoEspaco = novoTipo;
        }
 
        if (!string.IsNullOrEmpty(novaLocalizacao))
        {
            espaco.LocalizacaoEspaco = novaLocalizacao;
        }
 
        if (novaCapacidade > 0)
        {
            espaco.CapacidadeMax = novaCapacidade;
        }
 
        if (!string.IsNullOrEmpty(novoEstado))
        {
            espaco.EstadoEspaco = novoEstado;
        }
 
        Console.WriteLine("Espaço editado com sucesso.");
        GuardarDados();
        
    }
 
 
    // --------------------------------------------------- Persistência ------------------------------------------------
    // Cada lista é guardada num ficheiro JSON na pasta Dados/ (clientes.json, administradores.json,
    // equipamentos.json, espacos.json, reservas.json). Usa apenas JsonSerializer.Serialize / Deserialize
    // e File.WriteAllText / ReadAllText. Clientes e administradores ficam em ficheiros separados
    // para o Deserialize voltar a criar cada um como a classe certa (Cliente ou Utilizador).
 
    // ------------------------------------------------------------------ GUARDAR
 
    /// <summary>
    /// Guarda todas as listas em ficheiros JSON. É chamado no fim de cada operação que altera dados.
    /// </summary>
    /// 
    /// <exception cref="FicheiroDadosException">
    /// Lançada se ocorrer um erro de escrita ou se não houver permissão para guardar.
    /// </exception>
    /// 
    public void GuardarDados()
    {
        try
        {
            Directory.CreateDirectory(_pastaDados);
 
            // Separar os clientes dos administradores
            List<Cliente> clientes = new List<Cliente>();
            List<Utilizador> administradores = new List<Utilizador>();
            foreach (Utilizador u in Utilizadores)
            {
                if (u is Cliente cliente)
                    clientes.Add(cliente);
                else
                    administradores.Add(u);
            }
 
            GuardarLista("clientes.json", clientes);
            GuardarLista("administradores.json", administradores);
            GuardarLista("equipamentos.json", Equipamentos);
            GuardarLista("espacos.json", Espacos);
            GuardarLista("reservas.json", Reservas);
        }
        catch (IOException ex)
        {
            throw new FicheiroDadosException("Não foi possível guardar os dados: " + ex.Message, ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new FicheiroDadosException("Sem permissão para guardar os dados: " + ex.Message, ex);
        }
    }
 
     /// <summary>
    /// Converte uma lista para JSON e escreve-a num ficheiro da pasta de dados.
    /// </summary>
    /// 
    /// <typeparam name="T">Tipo dos elementos da lista.</typeparam>
    /// 
    /// <param name="nomeFicheiro">Nome do ficheiro de destino.</param>
    /// <param name="lista">Lista a guardar.</param>
    private void GuardarLista<T>(string nomeFicheiro, List<T> lista)
    {
        string json = JsonSerializer.Serialize(lista, _opcoes);
        File.WriteAllText(Path.Combine(_pastaDados, nomeFicheiro), json);
    }
 
    // ------------------------------------------------------------------ CARREGAR
 
     /// <summary>
    /// Carrega as listas dos ficheiros ao arrancar a aplicação e termina a sessão.
    /// Se um ficheiro não existir ou não puder ser lido, avisa e essa lista fica vazia.
    /// Se estiver corrompido, é também guardada uma cópia (.corrompido).
    /// As reservas sem cliente, sem espaço ou cujo espaço já não existe são ignoradas.
    /// </summary>
    public void CarregarDados()
    {
        List<Cliente> clientes = CarregarListaOuVazia<Cliente>("clientes.json");
        List<Utilizador> administradores = CarregarListaOuVazia<Utilizador>("administradores.json");
        List<Equipamento> equipamentos = CarregarListaOuVazia<Equipamento>("equipamentos.json");
        List<EspacoDesportivo> espacos = CarregarListaOuVazia<EspacoDesportivo>("espacos.json");
        List<Reserva> reservas = CarregarListaOuVazia<Reserva>("reservas.json");
 
        Utilizadores.Clear();
        Equipamentos.Clear();
        Espacos.Clear();
        Reservas.Clear();
        TerminarSessao(); // a sessão nunca é guardada
 
        foreach (Cliente c in clientes)
            Utilizadores.Add(c);
        foreach (Utilizador a in administradores)
            Utilizadores.Add(a);
 
        foreach (Equipamento e in equipamentos)
            Equipamentos.Add(e);
 
        // Cada espaço guardou cópias dos seus equipamentos: voltar a ligar aos equipamentos da lista (pelo id)
        foreach (EspacoDesportivo espaco in espacos)
        {
            List<Equipamento> ligados = new List<Equipamento>();
            foreach (Equipamento copia in espaco.Equipamentos)
            {
                foreach (Equipamento real in Equipamentos)
                {
                    if (real.IdEquipamento == copia.IdEquipamento)
                    {
                        ligados.Add(real);
                        break;
                    }
                }
            }
            espaco.Equipamentos = ligados;
            Espacos.Add(espaco);
        }
 
        // Cada reserva guardou cópias do cliente e do espaço: voltar a ligar aos objetos das listas (pelo id)
        foreach (Reserva r in reservas)
        {
            if (r.Cliente == null || r.Espaco == null)
            {
                Console.WriteLine("[Dados] Reserva nº " + r.Id + " ignorada: faltam dados.");
                continue;
            }
 
            EspacoDesportivo? espacoReal = null;
            foreach (EspacoDesportivo e in Espacos)
            {
                if (e.IdEspaco == r.Espaco.IdEspaco)
                {
                    espacoReal = e;
                    break;
                }
            }
 
            if (espacoReal == null)
            {
                Console.WriteLine("[Dados] Reserva nº " + r.Id + " ignorada: o espaço já não existe.");
                continue;
            }
            r.Espaco = espacoReal;
 
            // Se o cliente já foi removido, a reserva fica com a cópia que guardou (nome e email)
            foreach (Utilizador u in Utilizadores)
            {
                if (u is Cliente cliente && cliente.Id == r.Cliente.Id)
                {
                    r.Cliente = cliente;
                    break;
                }
            }
 
            Reservas.Add(r);
        }
    }
 
    /// <summary>
    /// Lê uma lista de um ficheiro JSON. Se o ficheiro estiver corrompido, tenta guardar uma cópia.
    /// </summary>
    /// 
    /// <typeparam name="T">Tipo dos elementos da lista.</typeparam>
    /// <param name="nomeFicheiro">Nome do ficheiro a ler.</param>
    /// 
    /// <returns>A lista lida do ficheiro.</returns>
    /// 
    /// <exception cref="FicheiroDadosException">
    /// Lançada se o ficheiro não existir, estiver vazio ou corrompido, ou não puder ser lido.
    /// </exception>
    /// 
    /// 
    private List<T> CarregarLista<T>(string nomeFicheiro)
    {
        string caminho = Path.Combine(_pastaDados, nomeFicheiro);

        if (!File.Exists(caminho))
            throw new FicheiroDadosException("O ficheiro " + nomeFicheiro + " não existe.");

        try
        {
            List<T>? lista = JsonSerializer.Deserialize<List<T>>(File.ReadAllText(caminho));
            if (lista == null)
                throw new FicheiroDadosException("O ficheiro " + nomeFicheiro + " está vazio.");

            return lista;
        }
        catch (JsonException ex)
        {
            // Guardar uma cópia para não se perder nada
            try { File.Copy(caminho, caminho + ".corrompido", true); }
            catch (IOException) { }

            throw new FicheiroDadosException(
                "O ficheiro " + nomeFicheiro + " está corrompido (cópia em " + nomeFicheiro + ".corrompido).", ex);
        }
        catch (IOException ex)
        {
            throw new FicheiroDadosException("Não foi possível ler o ficheiro " + nomeFicheiro + ".", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new FicheiroDadosException("Sem permissão para ler o ficheiro " + nomeFicheiro + ".", ex);
        }
    }

    // Tenta carregar a lista; se falhar, avisa e arranca com a lista vazia (a aplicação não pára).
    private List<T> CarregarListaOuVazia<T>(string nomeFicheiro)
    {
        try
        {
            return CarregarLista<T>(nomeFicheiro);
        }
        catch (FicheiroDadosException ex)
        {
            Console.WriteLine("[Dados] " + ex.Message + " Esta lista arranca vazia.");
            return new List<T>();
        }
    }
 
    // ------------------------------------------------------------------ DADOS INICIAIS
 
    /// <summary>
    /// Chamado depois de CarregarDados(). Garante que existe sempre um administrador
    /// (senão ninguém consegue entrar) e, se não houver quaisquer dados, cria dados de demonstração.
    /// </summary>
    /// 
    /// <exception cref="FicheiroDadosException">
    /// Lançada se não for possível guardar os dados criados.
    /// </exception>
    /// 
    /// 
    public void GarantirDadosIniciais()
    {
        bool tudoVazio = Utilizadores.Count == 0 && Espacos.Count == 0 && Equipamentos.Count == 0 && Reservas.Count == 0;
 
        bool haAdmin = false;
        foreach (Utilizador u in Utilizadores)
        {
            if (u.TipoDeUtilizador == "admin")
                haAdmin = true;
        }
 
        if (haAdmin && !tudoVazio)
            return;
 
        if (!haAdmin)
        {
            Utilizadores.Add(new Utilizador(Utilizador.CriarNovoId(Utilizadores), "Admin", "admin@teste.pt", "1234", "admin"));
            Console.WriteLine("[Dados] Administrador por omissão criado: admin@teste.pt");
        }
 
        if (tudoVazio)
        {
            Utilizadores.Add(new Cliente(Utilizador.CriarNovoId(Utilizadores), "Ana", "ana@teste.pt", "abc", "cliente"));
            Espacos.Add(new EspacoDesportivo(1, "Campo de Padel 1", "Padel", "Lisboa", 4, "Disponivel"));
            Equipamentos.Add(new Equipamento(1, "Raquete de Padel", "Raquete", 10));
            Equipamentos.Add(new Equipamento(2, "Raquete de Ténis", "Raquete", 10));
            Equipamentos.Add(new Equipamento(3, "Bola de Padel", "Bola", 20));
        }
 
        GuardarDados();
    }
}