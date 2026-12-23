using System;

/// <summary>
/// Representa um utilizador do sistema (administrador ou cliente).
/// </summary>

public class Utilizador
{

    /// <summary> Id do utilizador./// </summary>
    public int Id { get; set; }

    /// <summary> Nome do utilizador./// </summary>
    public string NomeUtilizador { get; set; }

    /// <summary> Email do utilizador./// </summary>
    public string Email { get; set; }

    /// <summary> Palavra-passe do utilizador./// </summary>
    public string PalavraPasse { get; set; }

    /// <summary> Tipo de utilizador: "admin" ou "cliente"./// </summary>
    public string TipoDeUtilizador { get; set; } = "";//admin ou cliente


    /// <summary>
    /// Cria um novo utilizador.
    /// </summary>
    /// 
    /// <param name="id">Id do utilizador.</param>
    /// <param name="nomeUtilizador">Nome do utilizador.</param>
    /// <param name="email">Email do utilizador.</param>
    /// <param name="palavraPasse">Palavra-passe do utilizador.</param>
    /// <param name="tipoDeUtilizador">"admin" ou "cliente".</param>

    // Construtor 
    public Utilizador(int id, string nomeUtilizador, string email, string palavraPasse, string tipoDeUtilizador)
    {
        Id = id;
        NomeUtilizador = nomeUtilizador;
        Email = email;
        PalavraPasse = palavraPasse;
        TipoDeUtilizador = tipoDeUtilizador;
    }

    // --------------------------------------------------- Metodos Auxiliares --------------------------------------------------


    /// <summary>
    /// Verifica se já existe um utilizador com o email indicado, sem distinguir maiúsculas de minúsculas.
    /// </summary>
    /// 
    /// <param name="utilizadores">Lista de utilizadores onde procurar.</param>
    /// <param name="email">Email a verificar.</param>
    /// 
    /// <returns>True se o email já existir; caso contrário, false.</returns>
    /// 
    public static bool EmailJaExiste(List<Utilizador> utilizadores, string email)
    {
        foreach (Utilizador u in utilizadores)
        {
            if (u.Email.ToLower() == email.ToLower())
            {
                return true;
            }
        }
        return false;
    }



     /// <summary>
    /// Calcula o próximo Id (maior Id existente + 1).
    /// </summary>
    /// 
    /// <param name="utilizadores">Lista de utilizadores existentes.</param>
    /// <returns>O novo Id.</returns>

    // Cria o proximo Id disponivel
    public static int CriarNovoId(List<Utilizador> utilizadores)
    {
        int maior = 0;

        foreach (Utilizador u in utilizadores)
        {
            if (u.Id > maior)
            {
                maior = u.Id;
            }
        }

        return maior + 1;
    }

    // --------------------- Registo --------------------------------------------------

    /// <summary>
    /// Regista um novo cliente e guarda os dados.
    /// </summary>
    /// 
    /// <param name="sistema">Sistema onde o cliente é registado.</param>
    /// <param name="nomeUtilizador">Nome do cliente.</param>
    /// <param name="email">Email do cliente.</param>
    /// <param name="palavraPasse">Palavra-passe do cliente.</param>
    /// 
    /// <returns>O cliente criado.</returns>
    /// 
    /// <exception cref="UtilizadorException">
    /// Lançada se algum campo estiver vazio ou se o email já existir.
    /// </exception>


    // Cria um Cliente e guarda-o na lista. Mostra mensagem se o email ja existir.
    public static Cliente RegistarCliente(Sistema sistema, string nomeUtilizador, string email, string palavraPasse)
    {
        if (string.IsNullOrWhiteSpace(nomeUtilizador)) {
            throw new UtilizadorException("O nome não pode estar vazio.");
        }
        if (string.IsNullOrWhiteSpace(email)) {
            throw new UtilizadorException("O email não pode estar vazio.");
        }
        if (string.IsNullOrWhiteSpace(palavraPasse)) {
            throw new UtilizadorException("A palavra-passe não pode estar vazia.");
        }
        if (EmailJaExiste(sistema.Utilizadores, email)) {
            throw new UtilizadorException("Este email já existe.");
        }
        
        Cliente novoCliente = new Cliente(CriarNovoId(sistema.Utilizadores), nomeUtilizador, email, palavraPasse, "cliente");
        sistema.Utilizadores.Add(novoCliente);
        Console.WriteLine("Registo feito com sucesso!");
        sistema.GuardarDados();
        return novoCliente;
    }


    /// <summary>
    /// Regista um novo administrador e guarda os dados.
    /// </summary>
    /// 
    /// <param name="sistema">Sistema onde o administrador é registado.</param>
    /// <param name="nomeUtilizador">Nome do administrador.</param>
    /// <param name="email">Email do administrador.</param>
    /// <param name="palavraPasse">Palavra-passe do administrador.</param>
    /// 
    /// <returns>O administrador criado.</returns>
    /// 
    /// <exception cref="UtilizadorException">
    /// Lançada se algum campo estiver vazio ou se o email já existir.
    /// </exception>


    // Cria um Utilizador (administrador) e guarda-o na lista. Mostra mensagem se o email ja existir.
    public static Utilizador RegistarAdministrador(Sistema sistema,string nomeUtilizador, string email, string palavraPasse)
    {
        if (string.IsNullOrWhiteSpace(nomeUtilizador)) {
            throw new UtilizadorException("O nome não pode estar vazio.");
        }
        if (string.IsNullOrWhiteSpace(email)) {
            throw new UtilizadorException("O email não pode estar vazio.");
        }
        if (string.IsNullOrWhiteSpace(palavraPasse)) {
            throw new UtilizadorException("A palavra-passe não pode estar vazia.");
        }
        if (EmailJaExiste(sistema.Utilizadores, email)) {
            throw new UtilizadorException("Este email já existe.");
        }
        
        Utilizador novoAdmin = new Utilizador(CriarNovoId(sistema.Utilizadores), nomeUtilizador, email, palavraPasse, "admin");
        sistema.Utilizadores.Add(novoAdmin);
        Console.WriteLine("Administrador registado com sucesso!");
      sistema.GuardarDados();
        return novoAdmin;
    }

    
    // -------------------- Login --------------------------------------------------


    /// <summary>
    /// Mostra o nome e o email deste utilizador, sem a palavra-passe.
    /// </summary>
    /// 
    /// <param name="utilizador">Não é utilizado pelo método.</param>

    public void MostrarPerfil(Utilizador utilizador)
    {
        Console.WriteLine("----------- O meu perfil -----------");
        Console.WriteLine("Nome: " + NomeUtilizador);
        Console.WriteLine("Email: " + Email);
        Console.WriteLine("------------------------------------");
    }

    // ----------------- Alterar Dados ------------------------------------------------

    /// <summary>
    /// Atualiza os dados de um utilizador e guarda-os. Os campos vazios mantêm o valor anterior.
    /// </summary>
    /// 
    /// <param name="sistema">Sistema onde o utilizador está registado.</param>
    /// <param name="nomeutilizador">Utilizador a atualizar.</param>
    /// <param name="novoNome">Novo nome.</param>
    /// <param name="novoEmail">Novo email.</param>
    /// <param name="novaPalavraPasse">Nova palavra-passe.</param>
    /// 
    /// <exception cref="UtilizadorException">
    /// Lançada se o novo email já pertencer a outro utilizador.
    /// </exception>

    // Atualiza os dados do utilizador. Lanca excecao se o novo email ja pertencer a outro utilizador
    public void AtualizarPerfil(Sistema sistema, Utilizador nomeutilizador, string novoNome, string novoEmail, string novaPalavraPasse)
    {
        // Se o email foi preenchido, 
        // o novo email é diferente do atual,
        // e já existe noutro utilizador, 
        // não deixa mudar o email
        if (!string.IsNullOrWhiteSpace(novoEmail) &&
            novoEmail.ToLower() != nomeutilizador.Email.ToLower() &&
            EmailJaExiste(sistema.Utilizadores,novoEmail))
        {
            throw new UtilizadorException("Este email já existe.");
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(novoNome)) {
                nomeutilizador.NomeUtilizador = novoNome;
            }
            if (!string.IsNullOrWhiteSpace(novoEmail)) {
                nomeutilizador.Email = novoEmail;
            }
            if (!string.IsNullOrWhiteSpace(novaPalavraPasse)) {
                nomeutilizador.PalavraPasse = novaPalavraPasse;
            }
            Console.WriteLine("Perfil atualizado com sucesso!");
            sistema.GuardarDados();
        }
    }

    // ----------------- Equipamentos ------------------------------------------------

    /// <summary>
    /// Mostra na consola todos os equipamentos registados.
    /// </summary>
    /// 
    /// <param name="sistema">Sistema que contém os equipamentos.</param>
    /// 
    public void MostrarEquipamentos(Sistema sistema)
    {
        if (sistema == null)
        {
            Console.WriteLine("Erro: O sistema é obrigatório.");
            return;
        }

        if (sistema.Equipamentos.Count == 0)
        {
            Console.WriteLine("Não existem equipamentos registados.");
            return;
        }

        Console.WriteLine("----- Lista de Equipamentos -----");

        foreach (Equipamento e in sistema.Equipamentos)
        {
            Console.WriteLine("Id: " + e.IdEquipamento);
            Console.WriteLine("Nome: " + e.NomeEquipamento);
            Console.WriteLine("Tipo: " + e.TipoEquipamento);
            Console.WriteLine("Quantidade disponível: " + e.QuantidadeDisponivel);
            Console.WriteLine("---------------------------------");
        }
    }

     /// <summary>
    /// Pesquisa equipamentos por tipo, sem distinguir maiúsculas de minúsculas, e mostra os resultados.
    /// </summary>
    /// 
    /// <param name="sistema">Sistema que contém os equipamentos.</param>
    /// <param name="tipo">Tipo de equipamento a pesquisar (obrigatório).</param>

    public void PesquisarEquipamentos(Sistema sistema, string tipo)
    {
        if (sistema == null)
        {
            Console.WriteLine("Erro: O sistema é obrigatório.");
            return;
        }

        if (tipo == null || tipo == "")
        {
            Console.WriteLine("Erro: Indique o tipo de equipamento a pesquisar.");
            return;
        }

        bool encontrou = false;

        Console.WriteLine("----- Resultado da Pesquisa -----");

        foreach (Equipamento e in sistema.Equipamentos)
        {
            if (e.TipoEquipamento.ToLower() == tipo.ToLower())
            {
                encontrou = true;
                Console.WriteLine("Id: " + e.IdEquipamento);
                Console.WriteLine("Nome: " + e.NomeEquipamento);
                Console.WriteLine("Tipo: " + e.TipoEquipamento);
                Console.WriteLine("Quantidade disponível: " + e.QuantidadeDisponivel);
                Console.WriteLine("---------------------------------");
            }
        }

        if (!encontrou)
        {
            Console.WriteLine("Nenhum equipamento encontrado do tipo \"" + tipo + "\".");
        }
    }


    





// ----------------- Espaços ------------------------------------------------

    /// <summary>
    /// Mostra na consola todos os espaços desportivos registados.
    /// </summary>
    /// 
    /// <param name="nossoSistema">Sistema que contém os espaços.</param>


    public void MostrarEspacos(Sistema nossoSistema)
    {
        if (nossoSistema.Espacos.Count == 0)
        {
            Console.WriteLine("Não existem espaços registados.");
            return;
        }

        Console.WriteLine("----- Lista de Espaços -----");

        foreach (EspacoDesportivo e in nossoSistema.Espacos)
        {
            Console.WriteLine("Id: " + e.IdEspaco);
            Console.WriteLine("Nome: " + e.NomeEspaco);
            Console.WriteLine("Tipo: " + e.TipoEspaco);
            Console.WriteLine("Localização: " + e.LocalizacaoEspaco);
            Console.WriteLine("Capacidade máxima: " + e.CapacidadeMax);
            Console.WriteLine("Estado: " + e.EstadoEspaco);
            Console.WriteLine("---------------------------------");
        }
    }


    /// <summary>
    /// Pesquisa espaços com filtros e mostra os resultados.
    /// Os filtros de texto vazios ou null são ignorados e não distinguem maiúsculas de minúsculas.
    /// Disponível para administradores e clientes.
    /// </summary>
    /// 
    /// <param name="nossoSistema">Sistema que contém os espaços.</param>
    /// <param name="tipo">Tipo de espaço (correspondência exata).</param>
    /// <param name="localizacao">Localização, ou parte dela.</param>
    /// <param name="estado">Estado do espaço (correspondência exata).</param>
    /// <param name="capacidadeMinima">Capacidade mínima pretendida; 0 ignora o filtro.</param>

    // admin, cliente: pesquisar com filtros
    // Qualquer filtro pode ficar vazio ("") ou null para ser ignorado.
    // capacidadeMinima = 0 ignora o filtro.
    public void PesquisarEspacos(Sistema nossoSistema ,string tipo, string localizacao, string estado, int capacidadeMinima)
    {
        bool encontrou = false;

        Console.WriteLine("----- Resultado da Pesquisa -----");

        foreach (EspacoDesportivo e in nossoSistema.Espacos)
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

            if (e.CapacidadeMax < capacidadeMinima)
            {
                corresponde = false;
            }

            if (corresponde)
            {
                encontrou = true;
                Console.WriteLine("Id: " + e.IdEspaco);
                Console.WriteLine("Nome: " + e.NomeEspaco);
                Console.WriteLine("Tipo: " + e.TipoEspaco);
                Console.WriteLine("Localização: " + e.LocalizacaoEspaco);
                Console.WriteLine("Capacidade máxima: " + e.CapacidadeMax);
                Console.WriteLine("Estado: " + e.EstadoEspaco);
                Console.WriteLine("---------------------------------");
               
            }
        }

        if (!encontrou)
        {
            Console.WriteLine("Nenhum espaço encontrado com esses filtros.");
        }
    }
}