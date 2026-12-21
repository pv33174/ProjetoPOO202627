using System;
using System.Collections.Generic;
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

   

   // Persistência
   /* public RepositorioJson Repositorio { get; set; } = null;
    private readonly object _lockGuardar = new object();*/

    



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
                r.Estado != "Expirada" &&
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
        else if (reserva.Estado != "Pendente" && reserva.Estado != "Confirmada")
        {
            Console.WriteLine("Esta reserva já não pode ser cancelada (estado: " + reserva.Estado + ").");
            return false;
        }
        else
        {
            reserva.Estado = "Cancelada";
        }

        Console.WriteLine("Reserva nº " + reserva.Id + " cancelada com sucesso.");
        return true;
    }

    // Devolve null se correu bem, ou a mensagem de erro
    public string AlterarReserva(int idReserva, Utilizador utilizador, DateTime novoDia,
                                 TimeSpan novaHoraInicio, TimeSpan novaHoraFim)
    {
        // 4.2: utilizador autenticado
        if (utilizador == null)
            return "Tem de iniciar sessão.";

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
            return "Reserva não encontrada.";

        // 4.2: pertence ao utilizador (ou é admin)
        if (utilizador is Cliente && reserva.Cliente.Id != utilizador.Id)
            return "Só pode alterar as suas reservas.";

        // 4.2: só Pendente ou Confirmada
        if (reserva.Estado != "Pendente" && reserva.Estado != "Confirmada")
            return "Esta reserva já não pode ser alterada (estado: " + reserva.Estado + ").";

        // 4.3: fim depois do início e não no passado
        if (novaHoraFim <= novaHoraInicio)
            return "A hora de fim tem de ser posterior à hora de início.";

        if (novoDia.Date.Add(novaHoraInicio) < DateTime.Now)
            return "Não é possível reservar no passado.";

        // 4.4: sobreposição, ignorando a própria reserva, as canceladas e as expiradas
        foreach (Reserva outra in Reservas)
        {
            if (outra.Id == reserva.Id) continue;
            if (outra.Espaco.IdEspaco != reserva.Espaco.IdEspaco) continue;
            if (outra.Estado == "Cancelada" || outra.Estado == "Expirada") continue;
            if (outra.Dia.Date != novoDia.Date) continue;

            if (novaHoraInicio < outra.HoraFim && novaHoraFim > outra.HoraInicio)
                return "O espaço já está reservado nesse horário.";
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
            Console.WriteLine("Estado inválido. Use \"Confirmada\" ou \"Cancelada\".");
            return false;
        }

        Reserva reserva = ObterReservaPorId(idReserva);

        if (reserva == null)
        {
            Console.WriteLine("Reserva não encontrada.");
            return false;
        }

        if (reserva.Estado == "Concluída" || reserva.Estado == "Expirada")
        {
            Console.WriteLine("Não é possível alterar uma reserva " + reserva.Estado + ".");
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
                    && r.Estado != "Expirada"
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

    // Estados automáticos das reservas. Devolve true se algum estado mudou.
    //  Regra 1: Confirmada cuja data+hora de FIM já passou  -> Concluída
    //  Regra 2: Pendente cuja data+hora de INÍCIO já passou -> Expirada (nunca Cancelada)
    //  (decisão: na Pendente conta a hora de início, porque depois de a reserva começar já não faz sentido confirmá-la;
    //   se o grupo preferir contar o dia inteiro, trocar r.HoraInicio por r.HoraFim na Regra 2)
    public bool AtualizarEstadosReservas()
    {
        DateTime agora = DateTime.Now;
        bool mudou = false;

        foreach (Reserva r in Reservas)
        {
            if (r.Estado == "Confirmada" && r.Dia.Date + r.HoraFim < agora)
            {
                r.Estado = "Concluída";
                mudou = true;
            }
            else if (r.Estado == "Pendente" && r.Dia.Date + r.HoraInicio < agora)
            {
                r.Estado = "Expirada";
                mudou = true;
            }
        }

        // Só guarda se alguma reserva mudou
        if (mudou)
        {
            GuardarDados();
        }

        return mudou;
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









// REMOVER UTILIZADOR
   /* public class UtilizadorInexistenteException : Exception
    {
        public UtilizadorInexistenteException(int id)
            : base("Não existe nenhum utilizador com o Id " + id + ".") { }
    }*/


    // Remove um utilizador. Regras:
    //  - Id inexistente -> UtilizadorInexistenteException
    //  - Não remove o administrador com sessão ativa nem o último administrador -> InvalidOperationException
    //  - Reservas: cancela as pendentes/confirmadas futuras; mantém as concluídas e as passadas
    public void RemoverUtilizador(int id)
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
            throw new UtilizadorInexistenteException(id);

        // 2. Não remover o utilizador com sessão ativa
        if (UtilizadorAutenticado != null && UtilizadorAutenticado.Id == id)
            throw new InvalidOperationException("Não pode remover o utilizador com sessão ativa.");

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
                throw new InvalidOperationException("Não pode remover o último administrador.");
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
        //GuardarDados();AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA(Apenas para eu achar mais rapido agora, depois tiro isto)
    }

    /*Atenção: as reservas concluídas continuam a apontar para um cliente que já não está em Utilizadores. Se o GuardarDados() / CarregarDados() ligarem a reserva ao cliente pelo Id, ao reabrir a app o cliente não é encontrado e pode dar erro ou null. Confirma como o carregamento resolve essa ligação. Se der problema, uma solução é, no carregamento, ignorar a ligação em falta e guardar o nome do cliente na própria reserva, para o relatório continuar a funcionar.*/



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






















//Socorro ;w;
/*


    // ------------------------- Persistência -------------------------

    // Grava os 4 ficheiros. O lock evita dois pedidos a escrever ao mesmo tempo.
    public void GuardarDados()
    {
        if (Repositorio == null)
            return;

        lock (_lockGuardar)
        {
            List<UtilizadorDto> utilizadoresDto = new List<UtilizadorDto>();
            foreach (Utilizador u in Utilizadores)
                utilizadoresDto.Add(Conversor.ParaDto(u));

            List<EquipamentoDto> equipamentosDto = new List<EquipamentoDto>();
            foreach (Equipamento e in Equipamentos)
                equipamentosDto.Add(Conversor.ParaDto(e));

            List<EspacoDto> espacosDto = new List<EspacoDto>();
            foreach (EspacoDesportivo e in Espacos)
                espacosDto.Add(Conversor.ParaDto(e));

            List<ReservaDto> reservasDto = new List<ReservaDto>();
            foreach (Reserva r in Reservas)
                reservasDto.Add(Conversor.ParaDto(r));

            Repositorio.Guardar("utilizadores.json", utilizadoresDto);
            Repositorio.Guardar("equipamentos.json", equipamentosDto);
            Repositorio.Guardar("espacos.json", espacosDto);
            Repositorio.Guardar("reservas.json", reservasDto);
        }
    }

    private static bool EstadoAtivo(string estado)
    {
        string e = estado.ToLower();
        return e == "pendente" || e == "confirmada";
    }

    // Lê os 4 ficheiros, valida, liga as reservas pelos ids e devolve a lista de avisos
    public List<string> CarregarDados()
    {
        List<string> avisos = new List<string>();

        if (Repositorio == null)
        {
            avisos.Add("Repositório não configurado: a arrancar sem dados.");
            return avisos;
        }

        Utilizadores.Clear();
        Equipamentos.Clear();
        Espacos.Clear();
        Reservas.Clear();
        UtilizadorAutenticado = null;

        List<UtilizadorDto> utilizadoresDto = Repositorio.Carregar<UtilizadorDto>("utilizadores.json", avisos);
        List<EquipamentoDto> equipamentosDto = Repositorio.Carregar<EquipamentoDto>("equipamentos.json", avisos);
        List<EspacoDto> espacosDto = Repositorio.Carregar<EspacoDto>("espacos.json", avisos);
        List<ReservaDto> reservasDto = Repositorio.Carregar<ReservaDto>("reservas.json", avisos);

        // ---- 1. Utilizadores ----
        HashSet<int> idsUtilizadores = new HashSet<int>();
        foreach (UtilizadorDto d in utilizadoresDto)
        {
            if (string.IsNullOrWhiteSpace(d.NomeUtilizador) || string.IsNullOrWhiteSpace(d.Email))
            {
                avisos.Add("Utilizador " + d.Id + " ignorado: nome ou email vazio.");
                continue;
            }
            if (!idsUtilizadores.Add(d.Id))
            {
                avisos.Add("Utilizador ignorado: Id " + d.Id + " duplicado.");
                continue;
            }
            if (Utilizador.EmailJaExiste(Utilizadores, d.Email))
            {
                avisos.Add("Utilizador " + d.Id + " ignorado: email " + d.Email + " duplicado.");
                continue;
            }

            Utilizador u = Conversor.ParaObjeto(d);
            if (u == null)
            {
                avisos.Add("Utilizador " + d.Id + " ignorado: tipo '" + d.Tipo + "' desconhecido.");
                continue;
            }

            Utilizadores.Add(u);
        }

        // ---- 2. Equipamentos ----
        HashSet<int> idsEquipamentos = new HashSet<int>();
        foreach (EquipamentoDto d in equipamentosDto)
        {
            if (!idsEquipamentos.Add(d.IdEquipamento))
            {
                avisos.Add("Equipamento ignorado: Id " + d.IdEquipamento + " duplicado.");
                continue;
            }
            Equipamentos.Add(Conversor.ParaObjeto(d));
        }

        // ---- 3. Espaços (liga os equipamentos pelo id) ----
        HashSet<int> idsEspacos = new HashSet<int>();
        foreach (EspacoDto d in espacosDto)
        {
            if (!idsEspacos.Add(d.IdEspaco))
            {
                avisos.Add("Espaço ignorado: Id " + d.IdEspaco + " duplicado.");
                continue;
            }

            EspacoDesportivo espaco = Conversor.ParaObjeto(d);

            foreach (int idEq in d.IdsEquipamentos)
            {
                Equipamento encontrado = null;
                foreach (Equipamento e in Equipamentos)
                {
                    if (e.IdEquipamento == idEq)
                    {
                        encontrado = e;
                        break;
                    }
                }

                if (encontrado == null)
                    avisos.Add("Espaço " + d.IdEspaco + ": equipamento " + idEq + " não existe, ignorado.");
                else
                    espaco.Equipamentos.Add(encontrado);
            }

            Espacos.Add(espaco);
        }

        // ---- 4. Reservas (liga utilizador e espaço pelo id) ----
        HashSet<int> idsReservas = new HashSet<int>();
        foreach (ReservaDto d in reservasDto)
        {
            DateTime dia = DateTime.MinValue;
            TimeSpan inicio = TimeSpan.Zero;
            TimeSpan fim = TimeSpan.Zero;
            string estado = d.Estado ?? "";

            if (!Conversor.TentarLerData(d.Dia, out dia) ||
                !Conversor.TentarLerHora(d.HoraInicio, out inicio) ||
                !Conversor.TentarLerHora(d.HoraFim, out fim))
            {
                avisos.Add("Reserva " + d.Id + " ignorada: data ou hora inválida.");
                continue;
            }
            if (fim <= inicio)
            {
                avisos.Add("Reserva " + d.Id + " ignorada: hora de fim não é depois da de início.");
                continue;
            }
            if (estado == "")
            {
                avisos.Add("Reserva " + d.Id + " ignorada: sem estado.");
                continue;
            }
            if (!idsReservas.Add(d.Id))
            {
                avisos.Add("Reserva ignorada: Id " + d.Id + " duplicado.");
                continue;
            }

            // Cliente
            Cliente cliente = null;
            foreach (Utilizador u in Utilizadores)
            {
                if (u.Id == d.IdUtilizador && u is Cliente c)
                {
                    cliente = c;
                    break;
                }
            }

            if (cliente == null)
            {
                // Cliente removido: só mantém reservas que já não estão ativas (concluídas/canceladas),
                // como decidido no passo 3.3. As ativas sem cliente são descartadas.
                if (!EstadoAtivo(estado) && !string.IsNullOrWhiteSpace(d.NomeCliente))
                {
                    cliente = new Cliente(d.IdUtilizador, d.NomeCliente, d.EmailCliente, "", "cliente");
                }
                else
                {
                    avisos.Add("Reserva " + d.Id + " ignorada: o utilizador " + d.IdUtilizador + " não existe.");
                    continue;
                }
            }

            // Espaço
            EspacoDesportivo espaco = null;
            foreach (EspacoDesportivo e in Espacos)
            {
                if (e.IdEspaco == d.IdEspaco)
                {
                    espaco = e;
                    break;
                }
            }

            if (espaco == null)
            {
                avisos.Add("Reserva " + d.Id + " ignorada: o espaço " + d.IdEspaco + " não existe.");
                continue;
            }

            // Sobreposição (só entre reservas não canceladas, no mesmo espaço e dia)
            if (estado.ToLower() != "cancelada")
            {
                bool sobreposta = false;
                foreach (Reserva outra in Reservas)
                {
                    if (outra.Espaco.IdEspaco == espaco.IdEspaco &&
                        outra.Dia.Date == dia.Date &&
                        outra.Estado.ToLower() != "cancelada" &&
                        inicio < outra.HoraFim && outra.HoraInicio < fim)
                    {
                        sobreposta = true;
                        break;
                    }
                }

                if (sobreposta)
                {
                    avisos.Add("Reserva " + d.Id + " ignorada: sobrepõe-se a outra reserva.");
                    continue;
                }
            }

            Reservas.Add(new Reserva(d.Id, cliente, espaco, dia, inicio, fim, estado));
        }

        // Próximo id livre: o Utilizador.CriarNovoId já calcula "maior id + 1" a cada chamada,
        // por isso fica sempre certo depois de carregar. Se algum dos teus métodos usar um
        // contador (ex.: proximoIdReserva), atualiza-o aqui com o maior id carregado + 1.

        return avisos;
    }

    // 1.11: garante um admin e, se estiver tudo vazio, cria dados de demonstração
    public void GarantirDadosIniciais()
    {
        bool temAdmin = false;
        foreach (Utilizador u in Utilizadores)
        {
            if (u.TipoDeUtilizador == "admin")
            {
                temAdmin = true;
                break;
            }
        }

        bool tudoVazio = Utilizadores.Count == 0 && Espacos.Count == 0 &&
                        Equipamentos.Count == 0 && Reservas.Count == 0;

        if (!temAdmin)
        {
            Utilizador.RegistarAdministrador(this, "Admin", "admin@teste.pt", "1234");
        }

        if (!tudoVazio)
            return;

        // ---- Dados de demonstração (só na primeira execução) ----
        Cliente ana = Utilizador.RegistarCliente(this, "Ana", "ana@teste.pt", "abc");

        IniciarSessao("admin@teste.pt", "1234");   // só para poder criar os dados
        AdicionarEspaco("Campo de Padel 1", "Padel", "Lisboa", 4, "Disponivel");
        AdicionarEquipamento("Raquete", "Padel", 10);
        AdicionarEquipamento("Bola", "Padel", 20);
        TerminarSessao();

        if (ana != null && Espacos.Count > 0)
        {
            // Uma concluída (para os relatórios) e uma confirmada futura
            Reservas.Add(new Reserva(1, ana, Espacos[0], DateTime.Today.AddDays(-7),
                new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), "concluída"));
            Reservas.Add(new Reserva(2, ana, Espacos[0], DateTime.Today.AddDays(2),
                new TimeSpan(18, 0, 0), new TimeSpan(19, 0, 0), "confirmada"));
        }

        GuardarDados();
    }
*/














//Ignorar 
    // ------------------------- Persistência -------------------------
    /*private const string FicheiroDados = "dados.json";

    public void GuardarDados()
    {
        DadosFicheiro dados = new DadosFicheiro();

        foreach (Utilizador u in Utilizadores)
        {
            UtilizadorDados ud = new UtilizadorDados();
            ud.Id = u.Id;
            ud.NomeUtilizador = u.NomeUtilizador;
            ud.Email = u.Email;
            ud.PalavraPasse = u.PalavraPasse;
            ud.TipoDeUtilizador = u.TipoDeUtilizador;
            dados.Utilizadores.Add(ud);
        }

        foreach (Equipamento e in Equipamentos)
        {
            EquipamentoDados ed = new EquipamentoDados();
            ed.IdEquipamento = e.IdEquipamento;
            ed.NomeEquipamento = e.NomeEquipamento;
            ed.TipoEquipamento = e.TipoEquipamento;
            ed.QuantidadeDisponivel = e.QuantidadeDisponivel;
            dados.Equipamentos.Add(ed);
        }

        foreach (EspacoDesportivo esp in Espacos)
        {
            EspacoDados sd = new EspacoDados();
            sd.IdEspaco = esp.IdEspaco;
            sd.NomeEspaco = esp.NomeEspaco;
            sd.TipoEspaco = esp.TipoEspaco;
            sd.LocalizacaoEspaco = esp.LocalizacaoEspaco;
            sd.CapacidadeMax = esp.CapacidadeMax;
            sd.EstadoEspaco = esp.EstadoEspaco;

            foreach (Equipamento e in esp.Equipamentos)
            {
                sd.IdsEquipamentos.Add(e.IdEquipamento);
            }

            dados.Espacos.Add(sd);
        }

        foreach (Reserva r in Reservas)
        {
            ReservaDados rd = new ReservaDados();
            rd.Id = r.Id;
            rd.IdCliente = r.Cliente.Id;
            rd.NomeCliente = r.Cliente.NomeUtilizador;
            rd.EmailCliente = r.Cliente.Email;
            rd.IdEspaco = r.Espaco.IdEspaco;
            rd.Dia = r.Dia;
            rd.HoraInicio = r.HoraInicio;
            rd.HoraFim = r.HoraFim;
            rd.Estado = r.Estado;
            dados.Reservas.Add(rd);
        }

        string json = JsonSerializer.Serialize(dados, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FicheiroDados, json);
    }

    // Devolve false se o ficheiro ainda não existe (1.ª vez que a app corre)
    public bool CarregarDados()
    {
        if (!File.Exists(FicheiroDados))
            return false;

        DadosFicheiro dados = JsonSerializer.Deserialize<DadosFicheiro>(File.ReadAllText(FicheiroDados));
        if (dados == null)
            return false;

        Utilizadores.Clear();
        Equipamentos.Clear();
        Espacos.Clear();
        Reservas.Clear();
        UtilizadorAutenticado = null;

        // 1. Utilizadores (clientes como Cliente, admins como Utilizador)
        foreach (UtilizadorDados ud in dados.Utilizadores)
        {
            if (ud.TipoDeUtilizador == "cliente")
                Utilizadores.Add(new Cliente(ud.Id, ud.NomeUtilizador, ud.Email, ud.PalavraPasse, ud.TipoDeUtilizador));
            else
                Utilizadores.Add(new Utilizador(ud.Id, ud.NomeUtilizador, ud.Email, ud.PalavraPasse, ud.TipoDeUtilizador));
        }

        // 2. Equipamentos
        foreach (EquipamentoDados ed in dados.Equipamentos)
        {
            Equipamentos.Add(new Equipamento(ed.IdEquipamento, ed.NomeEquipamento, ed.TipoEquipamento, ed.QuantidadeDisponivel));
        }

        // 3. Espaços (ligar os equipamentos pelo Id)
        foreach (EspacoDados sd in dados.Espacos)
        {
            EspacoDesportivo esp = new EspacoDesportivo(sd.IdEspaco, sd.NomeEspaco, sd.TipoEspaco,
                sd.LocalizacaoEspaco, sd.CapacidadeMax, sd.EstadoEspaco);

            foreach (int idEq in sd.IdsEquipamentos)
            {
                foreach (Equipamento e in Equipamentos)
                {
                    if (e.IdEquipamento == idEq)
                    {
                        esp.Equipamentos.Add(e);
                        break;
                    }
                }
            }

            Espacos.Add(esp);
        }

        // 4. Reservas (ligar cliente e espaço pelo Id)
        foreach (ReservaDados rd in dados.Reservas)
        {
            Cliente cliente = null;
            foreach (Utilizador u in Utilizadores)
            {
                if (u.Id == rd.IdCliente && u is Cliente c)
                {
                    cliente = c;
                    break;
                }
            }

            // Cliente já removido: recriar só para a reserva (não entra em Utilizadores)
            if (cliente == null)
                cliente = new Cliente(rd.IdCliente, rd.NomeCliente, rd.EmailCliente, "", "cliente");

            EspacoDesportivo espaco = null;
            foreach (EspacoDesportivo e in Espacos)
            {
                if (e.IdEspaco == rd.IdEspaco)
                {
                    espaco = e;
                    break;
                }
            }

            if (espaco == null)
                continue; // espaço desapareceu: ignora esta reserva

            Reservas.Add(new Reserva(rd.Id, cliente, espaco, rd.Dia, rd.HoraInicio, rd.HoraFim, rd.Estado));
        }

        return true;
    }*/
















    
}