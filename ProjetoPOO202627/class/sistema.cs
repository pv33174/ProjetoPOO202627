using System;
using System.Collections.Generic;

public class Sistema
{
 //Atributos
    public List<Utilizador> Utilizadores { get; set; } = new List<Utilizador>();
    public List<EspacoDesportivo> Espacos { get; set; } = new List<EspacoDesportivo>();
    public List<Equipamento> Equipamentos { get; set; } = new List<Equipamento>();
    public List<Reserva> Reservas { get; set; } = new List<Reserva>();
    // Utilizador com sessão iniciada (null = ninguém autenticado)
    public Utilizador UtilizadorAutenticado { get; set; } = null;

   
   // Construtor: colocar dados temporários de teste
    public Sistema()
    {
        EspacoDesportivo campo = new EspacoDesportivo(1, "Campo de Padel 1", "Padel", "Lisboa", 4, "Disponivel");

        // Exemplo: só funciona se criares o Equipamento antes
        // Equipamento raquete = new Equipamento(...);
        // campo.Equipamentos.Add(raquete);

        Espacos.Add(campo);

        Equipamento raquetePadel = new Equipamento(1, "Raquete de Padel", "Raquete", 10);
        Equipamentos.Add(raquetePadel);
        
        Equipamento raqueteTenis = new Equipamento(2, "Raquete de Ténis", "Raquete", 10);
        Equipamentos.Add(raqueteTenis);

        Equipamento bola = new Equipamento(3, "Bola de Padel", "Bola", 20);
        Equipamentos.Add(bola);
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

    // Inicia sessão com email e palavra-passe. Devolve true se correu bem.
    public bool IniciarSessao(string email, string palavraPasse)
    {
        foreach (Utilizador u in Utilizadores)
        {
            if (u.Email.ToLower() == email.ToLower() && u.PalavraPasse == palavraPasse)
            {
                UtilizadorAutenticado = u;
                Console.WriteLine("Sessão iniciada com sucesso!");
                return true;
            }
        }
        Console.WriteLine("Email ou palavra-passe incorretos.");
        return false;
    }

    public bool ValidarAdministrador()
    {
        Utilizador autenticado = UtilizadorAutenticado;

        if (autenticado == null)
        {
            Console.WriteLine("Nenhum utilizador autenticado.");
            return false;
        }

        if (autenticado is Cliente)
        {
            Console.WriteLine("Apenas o administrador pode fazer esta operação.");
            return false;
        }

        return true;
    }














    // -------------- Reservas ------------------------------------------------
    public Reserva CriarReserva(Cliente cliente, EspacoDesportivo espaco, DateTime dia,
                                TimeSpan horaInicio, TimeSpan horaFim)
    {
        if (cliente == null)
        {
            Console.WriteLine("Erro: O cliente é obrigatório.");
            return null;
        }

        if (espaco == null)
        {
            Console.WriteLine("Erro: O espaço desportivo é obrigatório.");
            return null;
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
            Console.WriteLine("Erro: O espaço não existe no sistema.");
            return null;
        }

        if (espaco.EstadoEspaco != "Disponivel")
        {
            Console.WriteLine("Erro: O espaço não está disponível para reservas.");
            return null;
        }

        if (horaFim <= horaInicio)
        {
            Console.WriteLine("Erro: A hora de fim tem de ser posterior à hora de início.");
            return null;
        }

        if (dia.Date.Add(horaInicio) < DateTime.Now)
        {
            Console.WriteLine("Erro: Não é possível reservar no passado.");
            return null;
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
                horaInicio < r.HoraFim &&
                horaFim > r.HoraInicio)
            {
                Console.WriteLine("Erro: Já existe uma reserva para esse espaço nesse horário.");
                return null;
            }
        }

        Reserva novaReserva = new Reserva(maiorId + 1, cliente, espaco, dia.Date, horaInicio, horaFim, "Pendente");

        Reservas.Add(novaReserva);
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
            Console.WriteLine("Reserva não encontrada.");
            return false;
        }

        if (reserva.Estado == "Cancelada")
        {
            Console.WriteLine("Essa reserva já está cancelada.");
            return false;
        }
        else
        {
            reserva.Estado = "Cancelada";
        }

        Console.WriteLine("Reserva nº " + reserva.Id + " cancelada com sucesso.");
        return true;
    }

    public bool AlterarReserva(Cliente cliente, int idReserva, DateTime novoDia,
                            TimeSpan novaHoraInicio, TimeSpan novaHoraFim)
    {
        Reserva reserva = ProcurarReservaDoCliente(cliente, idReserva);

        if (reserva == null)
        {
            Console.WriteLine("Reserva não encontrada.");
            return false;
        }

        if (reserva.Estado == "Cancelada")
        {
            Console.WriteLine("Não é possível alterar uma reserva cancelada.");
            return false;
        }

        if (novaHoraInicio >= novaHoraFim)
        {
            Console.WriteLine("A hora de início tem de ser anterior à hora de fim.");
            return false;
        }

        if (novoDia.Date < DateTime.Today)
        {
            Console.WriteLine("Não é possível reservar para uma data passada.");
            return false;
        }

        // Verifica se o novo horário colide com outra reserva no mesmo espaço
        foreach (Reserva r in Reservas)
        {
            if (r.Id != reserva.Id
                && r.Espaco == reserva.Espaco
                && r.Estado != "Cancelada"
                && r.Dia.Date == novoDia.Date
                && novaHoraInicio < r.HoraFim
                && novaHoraFim > r.HoraInicio)
            {
                Console.WriteLine("O espaço já está reservado nesse horário.");
                return false;
            }
        }

        reserva.Dia = novoDia.Date;
        reserva.HoraInicio = novaHoraInicio;
        reserva.HoraFim = novaHoraFim;
        Console.WriteLine("Reserva nº " + reserva.Id + " alterada com sucesso.");
        return true;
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
            Console.WriteLine("Estado inválido. Use \"Confirmada\" ou \"Cancelada\".");
            return false;
        }

        Reserva reserva = ObterReservaPorId(idReserva);

        if (reserva == null)
        {
            Console.WriteLine("Reserva não encontrada.");
            return false;
        }

        if (reserva.Estado == novoEstado)
        {
            Console.WriteLine("A reserva já está no estado " + novoEstado + ".");
            return false;
        }

        // Ao voltar a confirmar uma reserva cancelada, o horário pode já estar ocupado
        if (reserva.Estado == "Cancelada" && novoEstado == "Confirmada")
        {
            foreach (Reserva r in Reservas)
            {
                if (r.Id != reserva.Id
                    && r.Espaco == reserva.Espaco
                    && r.Estado != "Cancelada"
                    && r.Dia.Date == reserva.Dia.Date
                    && reserva.HoraInicio < r.HoraFim
                    && reserva.HoraFim > r.HoraInicio)
                {
                    Console.WriteLine("Não é possível confirmar: o espaço já está reservado nesse horário.");
                    return false;
                }
            }
        }

        reserva.Estado = novoEstado;
        Console.WriteLine("Estado da reserva nº " + reserva.Id + " atualizado para " + novoEstado + ".");
        return true;
    }

    // Listar Reservas
    public void ListarReservas()
    {
        // Só o administrador pode listar todas as reservas
        if (!ValidarAdministrador())
        {
            return;
        }

        if (Reservas.Count == 0)
        {
            Console.WriteLine("Não existem reservas.");
            return;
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
            Console.WriteLine("Erro: O nome do equipamento é obrigatório.");
            return;
        }

        if (tipo == null || tipo.Trim() == "")
        {
            Console.WriteLine("Erro: O tipo do equipamento é obrigatório.");
            return;
        }

        if (quantidade <= 0)
        {
            Console.WriteLine("Erro: A quantidade tem de ser superior a zero.");
            return;
        }

        //Evitar duplicados (mesmo nome e tipo)
        foreach (Equipamento e in Equipamentos)
        {
            if (e.NomeEquipamento.ToLower() == nome.ToLower() &&
                e.TipoEquipamento.ToLower() == tipo.ToLower())
            {
                Console.WriteLine("Erro: Já existe um equipamento com esse nome e tipo.");
                return;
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
            Console.WriteLine("Erro: Não existe nenhum equipamento com o Id " + idEquipamento + ".");
            return;
        }

        // Remover da lista geral
        Equipamentos.Remove(encontrado);

        // Remover também dos espaços desportivos que o tenham associado
        foreach (EspacoDesportivo espaco in Espacos)
        {
            espaco.Equipamentos.Remove(encontrado);
        }

        Console.WriteLine("Equipamento \"" + encontrado.NomeEquipamento + "\" removido com sucesso!");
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
            Console.WriteLine("Erro: Não existe nenhum equipamento com o Id " + idEquipamento + ".");
            return;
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
                Console.WriteLine("Erro: A quantidade não pode ser negativa.");
                return;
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
                Console.WriteLine("Erro: Já existe outro equipamento com esse nome e tipo.");
                return;
            }
        }

        // Aplicar as alterações (só depois de tudo validado)
        encontrado.NomeEquipamento = nomeFinal;
        encontrado.TipoEquipamento = tipoFinal;
        encontrado.QuantidadeDisponivel = quantidadeFinal;

        Console.WriteLine("Equipamento editado com sucesso!");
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
            Console.WriteLine("Erro: Espaço não encontrado.");
            return false;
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
            Console.WriteLine("Erro: Equipamento não encontrado.");
            return false;
        }

        // Evitar associar duas vezes o mesmo equipamento
        if (espaco.Equipamentos.Contains(equipamento))
        {
            Console.WriteLine("Erro: Esse equipamento já está associado a este espaço.");
            return false;
        }

        espaco.Equipamentos.Add(equipamento);
        Console.WriteLine("Equipamento associado ao espaço com sucesso.");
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
            Console.WriteLine("Erro: Espaço não encontrado.");
            return false;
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
            Console.WriteLine("Erro: Esse equipamento não está associado a este espaço.");
            return false;
        }

        espaco.Equipamentos.Remove(equipamento);
        Console.WriteLine("Equipamento desassociado do espaço com sucesso.");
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
            Console.WriteLine("Erro: Espaço não encontrado.");
            return false;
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
            Console.WriteLine("Erro: Espaço não encontrado.");
            return;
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
        
    }



























    
}