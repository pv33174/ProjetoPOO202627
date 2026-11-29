using System;
using System.Collections.Generic;

public class Sistema
{
 //Atributos
    public List<Utilizador> Utilizadores { get; set; } = new List<Utilizador>();
    public List<EspacoDesportivo> Espacos { get; set; } = new List<EspacoDesportivo>();
    public List<Equipamento> Equipamentos { get; set; } = new List<Equipamento>();
    public List<Reserva> Reservas { get; set; } = new List<Reserva>();




    // --------------------------------------------------- Metodos Auxiliares --------------------------------------------------
// Verifica se ja existe um utilizador com este email
    public bool EmailJaExiste(string email)
    {
        foreach (Utilizador u in Utilizadores)
        {
            if (u.Email.ToLower() == email.ToLower())
            {
                return true;
            }
        }
        return false;
    }

    // Cria o proximo Id disponivel
    public int CriarNovoId()
    {
        int maior = 0;

        foreach (Utilizador u in Utilizadores)
        {
            if (u.Id > maior)
            {
                maior = u.Id;
            }
        }

        return maior + 1;
    }

    // --------------------------------------------------- Registo --------------------------------------------------

    // Cria um Cliente e guarda-o na lista. Mostra mensagem se o email ja existir.
    public void RegistarUtilizador(string nomeUtilizador, string email, string palavraPasse)
    {
        if (EmailJaExiste(email))
        {
            Console.WriteLine("Este email já existe.");
        }
        else
        {
            Cliente novoCliente = new Cliente(CriarNovoId(), nomeUtilizador, email, palavraPasse, "cliente");
            Utilizadores.Add(novoCliente);
            Console.WriteLine("Registo feito com sucesso!");
        }
    }


    // Cria um Utilizador (administrador) e guarda-o na lista. Mostra mensagem se o email ja existir.
    public void RegistarAdministrador(string nomeUtilizador, string email, string palavraPasse)
    {
        if (EmailJaExiste(email))
        {
            Console.WriteLine("Este email já existe.");
        }
        else
        {
            Utilizador novoAdmin = new Utilizador(CriarNovoId(), nomeUtilizador, email, palavraPasse, "administrador");
            Utilizadores.Add(novoAdmin);
            Console.WriteLine("Administrador registado com sucesso!");
        }
    }

    /*
    // --------------------------------------------------- Login --------------------------------------------------

    // Devolve o utilizador com essas credenciais, ou null se nao existir
    public Utilizador EfetuarLogin(string email, string palavraPasse)
    {
        return Utilizadores.FirstOrDefault(u =>
            string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)
            && u.PalavraPasse == palavraPasse);
    }


    // --------------------------------------------------- Reservas ------------------------------------------------

    public List<Reserva> ObterReservasDoUtilizador(Utilizador utilizador)
    {
        return Reservas
            .Where(r => r.Cliente == utilizador)
            .ToList();
    }

    // --------------------------------------------------- Alterar Dados ------------------------------------------------
    
    // Atualiza os dados do utilizador. Lanca excecao se o novo email ja pertencer a outro utilizador
    public void AtualizarPerfil(Utilizador utilizador, string novoNome, string novoEmail, string novaPalavraPasse)
    {
        bool emailUsadoPorOutro = Utilizadores.Any(u =>
            u.Id != utilizador.Id &&
            string.Equals(u.Email, novoEmail, StringComparison.OrdinalIgnoreCase));

        if (emailUsadoPorOutro)
            throw new InvalidOperationException("Ja existe outro utilizador com esse email.");

        utilizador.NomeUtilizador = novoNome;
        utilizador.Email = novoEmail;
        utilizador.PalavraPasse = novaPalavraPasse;
    }

    
    */

    






















    /*
        // Guardar novo utilizador
    public void GuardarUtilizador(Utilizador utilizador)
    {
        Utilizadores.Add(utilizador);
    }


    // Procurar por email
    public Utilizador? ObterPorEmail(string email)
    {
        foreach (Utilizador u in Utilizadores)
        {
            if (string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase))
            {
                return u;
            }
        }

        return null;
    }


    // Procurar por ID
    public Utilizador? ObterPorId(int id)
    {
        foreach (Utilizador u in Utilizadores)
        {
            if (u.Id == id)
            {
                return u;
            }
        }

        return null;
    }


    // Reservas de um utilizador
    public List<Reserva> ObterReservasPorUtilizador(int idUtilizador)
    {
        List<Reserva> resultado = new List<Reserva>();

        foreach (Reserva r in Reservas)
        {
            if (r.Cliente.Id == idUtilizador)
            {
                resultado.Add(r);
            }
        }

        return resultado;
    }




    // Guardar reserva
    public void GuardarReserva(Reserva reserva)
    {
        Reservas.Add(reserva);
    }


    // Atribuir ID à reserva
    public int AtribuirIdReserva()
    {
        return Reservas.Count + 1;
    }


    // Obter todos os utilizadores
    public List<Utilizador> ObterTodos()
    {
        return Utilizadores;
    }


    // Métodos do Espaço
    public void CriarEspaco() { }
    public void EliminarEspaco() { }
    public void AlterarEspaco() { }


    // Métodos Equipamentos
    public void CriarEquipamento() { }
    public void EliminarEquipamento() { }
    public void AlterarEquipamento() { }


    // Métodos Admin - Utilizadores
    public void ConsultarUtilizadores() { }
    public void EliminarUtilizador() { }
    
    */


    
}