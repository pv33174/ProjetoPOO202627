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

        Reserva novaReserva = new Reserva(maiorId + 1, cliente, espaco, dia.Date, horaInicio, horaFim, "Confirmada");

        Reservas.Add(novaReserva);
        return novaReserva;
    }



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