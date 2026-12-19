public class DadosFicheiro
{
    public List<UtilizadorDados> Utilizadores { get; set; } = new List<UtilizadorDados>();
    public List<EquipamentoDados> Equipamentos { get; set; } = new List<EquipamentoDados>();
    public List<EspacoDados> Espacos { get; set; } = new List<EspacoDados>();
    public List<ReservaDados> Reservas { get; set; } = new List<ReservaDados>();
}

public class UtilizadorDados
{
    public int Id { get; set; }
    public string NomeUtilizador { get; set; } = "";
    public string Email { get; set; } = "";
    public string PalavraPasse { get; set; } = "";
    public string TipoDeUtilizador { get; set; } = "";
}

public class EquipamentoDados
{
    public int IdEquipamento { get; set; }
    public string NomeEquipamento { get; set; } = "";
    public string TipoEquipamento { get; set; } = "";
    public int QuantidadeDisponivel { get; set; }
}

public class EspacoDados
{
    public int IdEspaco { get; set; }
    public string NomeEspaco { get; set; } = "";
    public string TipoEspaco { get; set; } = "";
    public string LocalizacaoEspaco { get; set; } = "";
    public int CapacidadeMax { get; set; }
    public string EstadoEspaco { get; set; } = "";
    public List<int> IdsEquipamentos { get; set; } = new List<int>();
}

public class ReservaDados
{
    public int Id { get; set; }
    public int IdCliente { get; set; }
    // Guardados para as reservas concluídas continuarem a ter cliente
    // mesmo depois de o utilizador ser removido
    public string NomeCliente { get; set; } = "";
    public string EmailCliente { get; set; } = "";
    public int IdEspaco { get; set; }
    public DateTime Dia { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFim { get; set; }
    public string Estado { get; set; } = "";
}