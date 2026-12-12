using System;

public class Utilizador
{
    public int Id { get; set; }
    public string NomeUtilizador { get; set; }
    public string Email { get; set; }
    public string PalavraPasse { get; set; }
    public string TipoDeUtilizador { get; set; } = "";//admin ou cliente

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
    // Verifica se ja existe um utilizador com este email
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
    // Cria um Cliente e guarda-o na lista. Mostra mensagem se o email ja existir.
    public static Cliente RegistarCliente(Sistema sistema, string nomeUtilizador, string email, string palavraPasse)
    {
        if (string.IsNullOrWhiteSpace(nomeUtilizador)) {
            Console.WriteLine("O nome não pode estar vazio.");
        }
        else if (string.IsNullOrWhiteSpace(email)) {
            Console.WriteLine("O email não pode estar vazio.");
        }
        else if (string.IsNullOrWhiteSpace(palavraPasse)) {
            Console.WriteLine("A palavra-passe não pode estar vazia.");
        }
        else if (EmailJaExiste(sistema.Utilizadores, email)) {
            Console.WriteLine("Este email já existe.");
        }
        Cliente novoCliente = new Cliente(CriarNovoId(sistema.Utilizadores), nomeUtilizador, email, palavraPasse, "cliente");
        sistema.Utilizadores.Add(novoCliente);
        Console.WriteLine("Registo feito com sucesso!");
        return novoCliente;
    }


    // Cria um Utilizador (administrador) e guarda-o na lista. Mostra mensagem se o email ja existir.
    public static Utilizador RegistarAdministrador(Sistema sistema,string nomeUtilizador, string email, string palavraPasse)
    {
        if (string.IsNullOrWhiteSpace(nomeUtilizador)) {
            Console.WriteLine("O nome não pode estar vazio.");
        }
        else if (string.IsNullOrWhiteSpace(email)) {
            Console.WriteLine("O email não pode estar vazio.");
        }
        else if (string.IsNullOrWhiteSpace(palavraPasse)) {
            Console.WriteLine("A palavra-passe não pode estar vazia.");
        }
        else if (EmailJaExiste(sistema.Utilizadores, email)) {
            Console.WriteLine("Este email já existe.");
        }
        
        Utilizador novoAdmin = new Utilizador(CriarNovoId(sistema.Utilizadores), nomeUtilizador, email, palavraPasse, "admin");
        sistema.Utilizadores.Add(novoAdmin);
        Console.WriteLine("Administrador registado com sucesso!");
        return novoAdmin;
    }

    
    // -------------------- Login --------------------------------------------------
    // Mostra os dados do utilizador (sem a palavra-passe)
    public void MostrarPerfil(Utilizador utilizador)
    {
        Console.WriteLine("----------- O meu perfil -----------");
        Console.WriteLine("Nome: " + NomeUtilizador);
        Console.WriteLine("Email: " + Email);
        Console.WriteLine("------------------------------------");
    }

    // ----------------- Alterar Dados ------------------------------------------------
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
            Console.WriteLine("Este email já existe.");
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
        }
    }

    // ----------------- Equipamentos ------------------------------------------------
    public void MostrarEquipamentos(Sistema nossoSistema)
    {
        if (nossoSistema == null)
        {
            Console.WriteLine("Erro: O sistema é obrigatório.");
            return;
        }

        if (nossoSistema.Equipamentos.Count == 0)
        {
            Console.WriteLine("Não existem equipamentos registados.");
            return;
        }

        Console.WriteLine("----- Lista de Equipamentos -----");

        foreach (Equipamento e in nossoSistema.Equipamentos)
        {
            Console.WriteLine("Id: " + e.IdEquipamento);
            Console.WriteLine("Nome: " + e.NomeEquipamento);
            Console.WriteLine("Tipo: " + e.TipoEquipamento);
            Console.WriteLine("Quantidade disponível: " + e.QuantidadeDisponivel);
            Console.WriteLine("---------------------------------");
        }
    }

    public void PesquisarEquipamentos(Sistema nossoSistema, string tipo)
    {
        if (nossoSistema == null)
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

        foreach (Equipamento e in nossoSistema.Equipamentos)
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




























    /*
    //Metodos Utilizador
    public void EfetuarLogin() {}
    public void AtualizarPerfil() {}



        static string PedirEmail()
        {
            string email;
            Console.WriteLine("Insira o seu Email: ");
            email = Console.ReadLine();
            email = ValidarEmail(email);

            return email;
        }

        // Email válido: não vazio e com @
        static string ValidarEmail(string email)
        {
            while (email.Trim() == "" || !email.Contains("@"))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Email Inválido");
                Console.ResetColor();
                Console.WriteLine("Insira o seu Email novamente: ");

                email = Console.ReadLine();
            }
        }

        // ------ Atribuir ID ------
        static int AtribuirId(Sistema nossoSistema)
        {
            int maior = 0;

            foreach (Utilizador u in nossoSistema.Utilizadores)
            {
                if (u.Id > maior)
                {
                    maior = u.Id;
                }
            }

            return maior + 1;
        }

        // ------ Pedir Palavra-passe ------
        static string PedirPalavraPasse()
        {
            Console.WriteLine("Insira a Palavra-passe: ");
            string pass = Console.ReadLine();

                while (pass.Trim() == "")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Palavra-passe inválida.");
                    Console.ResetColor();
                    Console.WriteLine("Insira a Palavra-passe novamente: ");
                    pass = Console.ReadLine();
                }

            return pass;
        }

        // ------ Pedir Nome ------
        static string PedirNome()
        {
            string nome;
            Console.WriteLine("Insira o seu Nome: ");
            nome = Console.ReadLine();
            nome = ValidarNome(nome);

            return nome;
        }

        static string ValidarNome(string nome)
        {
            while (nome.Trim() == "")
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Nome Inválido");
                Console.ResetColor();
                Console.WriteLine("Insira o Nome novamente: ");

                nome = Console.ReadLine();
            }

            return nome;
        }


        // ------ Adicionar à lista o utilizador ------
        static void ListarUtilizadores()
        {
            foreach (Utilizador u in Utilizadores)
            {
                Console.WriteLine("ID: " + u.Id + " ; Nome: " + u.NomeUtilizador + " ; Email: " + u.Email);
            }
        }
    
    */

}