
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
 
 
 
 
public class Sistema
{
 //Atributos
    public List<Utilizador> Utilizadores { get; set; } = new List<Utilizador>();
    public List<EspacoDesportivo> Espacos { get; set; } = new List<EspacoDesportivo>();
    public List<Equipamento> Equipamentos { get; set; } = new List<Equipamento>();
    public List<Reserva> Reservas { get; set; } = new List<Reserva>();
    // Utilizador com sessão iniciada (null = ninguém autenticado)
    public Utilizador UtilizadorAutenticado { get; set; } = null;
 
    // Persistência: pasta onde ficam os ficheiros JSON (definida no construtor)
    private readonly string _pastaDados;
    private static readonly JsonSerializerOptions _opcoes = new JsonSerializerOptions { WriteIndented = true };
 
    
 
 
 
    // Construtor: recebe a pasta onde ficam os ficheiros de dados (pasta Dados/)
    public Sistema(string pastaDados = "Dados")
    {
        _pastaDados = pastaDados;
    }
 
 
 
 
 
 
 
 
 
 
 
 
    // --------------------------------------------------- Autenticação ------------------------------------------------
    // Devolve true se existir um utilizador autenticado
    public bool EstaAutenticado()
    {
        return UtilizadorAutenticado != null;
    }
 
    public void TerminarSessao()
    {
        UtilizadorAutenticado = null;
    }
 
    // Inicia sessão com email e palavra-passe. Lança LoginInvalidoException se falhar.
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
 
    // Lança NaoAutenticadoException se não houver sessão e AcessoNegadoException se não for administrador.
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
    public Reserva CriarReserva(Cliente cliente, EspacoDesportivo espaco, DateTime dia,
                                TimeSpan horaInicio, TimeSpan horaFim)
    {
        if (cliente == null){
            throw new NaoAutenticadoException("Tem de iniciar sessão para reservar.");
        }

        if (cliente == null)
        {
            throw new ReservaException("O cliente é obrigatório.");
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
 
    // Procura uma reserva pelo id, mas só se pertencer ao cliente indicado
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
 
    // Devolve null se correu bem, ou a mensagem de erro
    public string AlterarReserva(int idReserva, Utilizador utilizador, DateTime novoDia,
                                 TimeSpan novaHoraInicio, TimeSpan novaHoraFim)
    {
        // 4.2: utilizador autenticado
        if (utilizador == null)
            throw new NaoAutenticadoException("Tem de iniciar sessão.");
 
        // 4.2: a reserva existe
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
 
        // 4.2: pertence ao utilizador (ou é admin)
        if (utilizador is Cliente && reserva.Cliente.Id != utilizador.Id)
            throw new ReservaException("Só pode alterar as suas reservas.");
 
        // 4.2: só Pendente ou Confirmada
        if (reserva.Estado != "Pendente" && reserva.Estado != "Confirmada")
            throw new ReservaException("Esta reserva já não pode ser alterada (estado: " + reserva.Estado + ").");
 
        // 4.3: fim depois do início e não no passado
        if (novaHoraFim <= novaHoraInicio)
            throw new ReservaException("A hora de fim tem de ser posterior à hora de início.");
 
        if (novoDia.Date.Add(novaHoraInicio) < DateTime.Now)
            throw new ReservaException("Não é possível reservar no passado.");
 
        // 4.4: sobreposição, ignorando a própria reserva, as canceladas e as expiradas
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
 
        // 4.5: uma reserva Confirmada que foi alterada volta a Pendente (sugestão)
        if (reserva.Estado == "Confirmada")
            reserva.Estado = "Pendente";
 
        GuardarDados();   // 4.6
        return null;
    }
 
    // Atualizar Estado Reserva
    public bool AtualizarEstadoReserva(int idReserva, string novoEstado)
    {
        // Só o administrador pode atualizar o estado da reserva
        if (!ValidarAdministrador())
        {
            return false;
        }
 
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


    // Listar Reservas
    public void ListarReservas()
    {
        AtualizarEstadosReservas();

        // Só o administrador pode listar todas as reservas
        if (!ValidarAdministrador())
        {
            return;
        }
 
        if (Reservas.Count == 0)
        {
            throw new ReservaException("Não existem reservas.");
        }
 
        foreach (Reserva r in Reservas)
        {
            MostrarReserva(r);
        }
    }
 
    // Mostrar Reserva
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
 
    // Obter Reserva Por Id
    public Reserva ObterReservaPorId(int idReserva)
    {
        //só o administrador pode obter reservas de um espaço
        if (!ValidarAdministrador())
        {
            return null;
        }
        
        foreach (Reserva r in Reservas)
        {
            if (r.Id == idReserva)
            {
                return r;
            }
        }
        return null;
    }
 
    // Obter Reservas Espaço
    public List<Reserva> ObterReservasEspaco(EspacoDesportivo espaco)
    {
        // Só o administrador pode obter reservas de um espaço
        if (!ValidarAdministrador())
        {
            return null;
        }
 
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
    public void AdicionarEquipamento(string nome, string tipo, int quantidade)
    {
        // Só o administrador pode adicionar
        if (!ValidarAdministrador())
        {
            return;
        }
 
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
 
    public void RemoverEquipamento(int idEquipamento)
    {
        // Só o administrador pode remover
        if (!ValidarAdministrador())
        {
            return;
        }
 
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
 
 
    public void EditarEquipamento(int idEquipamento, string novoNome, string novoTipo, int novaQuantidade)
    {
        // Só o administrador pode editar
        if (!ValidarAdministrador())
        {
            return;
        }
 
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
 
    public bool AssociarEquipamentoAEspaco(int idEspaco, int idEquipamento)
    {
        // Só o administrador pode associar
        if (!ValidarAdministrador())
        {
            return false;
        }
 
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
 
    public bool DesassociarEquipamentoDeEspaco(int idEspaco, int idEquipamento)
    {
        // Só o administrador pode desassociar
        if (!ValidarAdministrador())
        {
            return false;
        }
 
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
    public void ListarUtilizadores()
    {
        // Só o administrador pode listar
        if (!ValidarAdministrador())
        {
            return;
        }
 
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
 
    public Utilizador ObterUtilizadorPorId(int id)
    {
        // Só o administrador pode pesquisar
        if (!ValidarAdministrador())
        {
            return null;
        }
 
        // Procurar pelo Id
        foreach (Utilizador u in Utilizadores)
        {
            if (u.Id == id)
            {
                return u;
            }
        }
 
        Console.WriteLine("Erro: Não existe nenhum utilizador com o Id " + id + ".");
        return null;
    }
 
    public Utilizador ObterUtilizadorPorEmail(string email)
    {
        // Só o administrador pode pesquisar
        if (!ValidarAdministrador())
        {
            return null;
        }
 
        // Procurar pelo Email
        foreach (Utilizador u in Utilizadores)
        {
            if (u.Email == email)
            {
                return u;
            }
        }
 
        Console.WriteLine("Erro: Não existe nenhum utilizador com o Email " + email + ".");
        return null;
    }
 
 
 
    // Remove um utilizador. Devolve null se correu bem, ou a mensagem de erro.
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
            return "Utilizador não encontrado.";

        // 2. Não remover o utilizador com sessão ativa
        if (UtilizadorAutenticado != null && UtilizadorAutenticado.Id == id)
            return "Não pode remover o utilizador com sessão ativa.";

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
                return "Não pode remover o último administrador.";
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
    // Obter Espaço Por Id
    public EspacoDesportivo ObterEspacoPorId(int idEspaco)
    {
        // Só o administrador pode obter espaços
        if (!ValidarAdministrador())
        {
            return null;
        }
 
        foreach (EspacoDesportivo e in Espacos)
        {
            if (e.IdEspaco == idEspaco)
            {
                return e;
            }
        }
        return null;
    }
 
 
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
 
    // Auxiliar: mostra um espaço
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
 
    // Procurar um espaço pelo Id (devolve null se não existir)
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
 
    // admin: adicionar espaço (o Id é atribuído automaticamente)
    public EspacoDesportivo AdicionarEspaco(string nome, string tipo, string localizacao,
                                            int capacidadeMax, string estado)
    {
        // Só o administrador pode criar espaços
        if (!ValidarAdministrador())
        {
            return null;
        }
 
        if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(tipo) ||
            string.IsNullOrEmpty(localizacao))
        {
            Console.WriteLine("Erro: Nome, tipo e localização são obrigatórios.");
            return null;
        }
 
        if (capacidadeMax <= 0)
        {
            Console.WriteLine("Erro: A capacidade máxima tem de ser maior que zero.");
            return null;
        }
 
        if (estado != "Disponivel" && estado != "Indisponivel")
        {
            Console.WriteLine("Erro: O estado tem de ser \"Disponivel\" ou \"Indisponivel\".");
            return null;
            
        }
 
        if (UtilizadorAutenticado.TipoDeUtilizador.ToLower() != "admin")
        {
            Console.WriteLine("Erro: Apenas o administrador pode adicionar espaços.");
            return null;
        }
 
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
 
 
    // admin: remover espaço
    public bool RemoverEspaco(int idEspaco)
    {
        // Só o administrador pode remover espaços
        if (!ValidarAdministrador())
        {
            return false;
        }
 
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
                Console.WriteLine("Erro: Não é possível remover um espaço com reservas ativas.");
                return false;
            }
        }
 
        Espacos.Remove(espaco);
        Console.WriteLine("Espaço removido com sucesso.");
        GuardarDados();
        return true;
    }
 
    // admin: editar espaço
    // Para não alterar um campo: texto "" / null, ou número 0.
    public void EditarEspaco(int idEspaco, string novoNome, string novoTipo,
                            string novaLocalizacao, int novaCapacidade, string novoEstado)
    {
        // Só o administrador pode editar espaços
        if (!ValidarAdministrador())
        {
            return;
        }
 
        EspacoDesportivo espaco = ObterEspacoPorId(idEspaco);
 
        if (espaco == null)
        {
            throw new EspacoInexistenteException("Espaço não encontrado.");
        }
 
        if (novoEstado != null && novoEstado != "" &&
            novoEstado != "Disponivel" && novoEstado != "Indisponivel")
        {
            Console.WriteLine("Erro: O estado tem de ser \"Disponivel\" ou \"Indisponivel\".");
            return;
        }
 
        if (novaCapacidade < 0)
        {
            Console.WriteLine("Erro: A capacidade não pode ser negativa.");
            return;
        }
 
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
            throw new FicheiroDadosException("Erro ao guardar os dados: " + ex.Message, ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            throw new FicheiroDadosException("Sem permissão para guardar os dados: " + ex.Message, ex);
        }
    }
 
    // Converte a lista para JSON e escreve no ficheiro
    private void GuardarLista<T>(string nomeFicheiro, List<T> lista)
    {
        string json = JsonSerializer.Serialize(lista, _opcoes);
        File.WriteAllText(Path.Combine(_pastaDados, nomeFicheiro), json);
    }
 
    // ------------------------------------------------------------------ CARREGAR
 
    /// <summary>
    /// Carrega as listas dos ficheiros ao arrancar a aplicação.
    /// Ficheiro inexistente: a lista fica vazia. Ficheiro corrompido: avisa, guarda uma cópia
    /// (.corrompido) e só essa lista fica vazia.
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
 
    // Lê uma lista do ficheiro. Lança FicheiroDadosException se o ficheiro não existir,
    // estiver vazio, corrompido ou não puder ser lido.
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
    /// (senão ninguém consegue entrar) e, na 1.ª execução, cria dados de demonstração.
    /// </summary>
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