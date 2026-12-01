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


    // --------------------------------------------------- Reservas ------------------------------------------------
    public List<Reserva> ObterReservasDoUtilizador(Utilizador utilizador)
    {
        List<Reserva> reservasDoUtilizador = new List<Reserva>();

        foreach (Reserva r in Reservas)
        {
            if (r.Cliente == utilizador)
            {
                reservasDoUtilizador.Add(r);
            }
        }

        return reservasDoUtilizador;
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

    






















    /*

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