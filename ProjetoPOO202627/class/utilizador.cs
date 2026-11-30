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
    public bool EmailJaExiste(List<Utilizador> utilizadores, string email)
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
    public int CriarNovoId(List<Utilizador> utilizadores)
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
    public void RegistarCliente(Sistema sistema, string nomeUtilizador, string email, string palavraPasse)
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
        else {
            Cliente novoCliente = new Cliente(CriarNovoId(sistema.Utilizadores), nomeUtilizador, email, palavraPasse, "cliente");
            sistema.Utilizadores.Add(novoCliente);
            Console.WriteLine("Registo feito com sucesso!");
        }
    }


    // Cria um Utilizador (administrador) e guarda-o na lista. Mostra mensagem se o email ja existir.
    public void RegistarAdministrador(Sistema sistema,string nomeUtilizador, string email, string palavraPasse)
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
        else{
            Utilizador novoAdmin = new Utilizador(CriarNovoId(sistema.Utilizadores), nomeUtilizador, email, palavraPasse, "administrador");
            sistema.Utilizadores.Add(novoAdmin);
            Console.WriteLine("Administrador registado com sucesso!");
        }
    }

    
    // -------------------- Login --------------------------------------------------

    // Devolve o utilizador com essas credenciais, ou null se nao existir
    public Utilizador EfetuarLogin(List<Utilizador> utilizadores,string email, string palavraPasse)
    {
        foreach (Utilizador u in utilizadores)
        {
            if (u.Email.ToLower() == email.ToLower() && u.PalavraPasse == palavraPasse)
            {
                return u;
            }
        }

        return null;
    }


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
            Console.WriteLine("Novo perfil: Nome:" + nomeutilizador.NomeUtilizador + ", Email: " + nomeutilizador.Email + ", Palavra-passe: " + nomeutilizador.PalavraPasse);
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