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