public class UtilizadorDto
{
    public int Id { get; set; }
    public string NomeUtilizador { get; set; } = "";
    public string Email { get; set; } = "";
    public string PalavraPasse { get; set; } = "";
    public string Tipo { get; set; } = "";   // "Cliente" ou "Administrador"
}

public class EquipamentoDto
{
    public int IdEquipamento { get; set; }
    public string NomeEquipamento { get; set; } = "";
    public string TipoEquipamento { get; set; } = "";
    public int QuantidadeDisponivel { get; set; }
}

public class EspacoDto
{
    public int IdEspaco { get; set; }
    public string NomeEspaco { get; set; } = "";
    public string TipoEspaco { get; set; } = "";
    public string LocalizacaoEspaco { get; set; } = "";
    public int CapacidadeMax { get; set; }
    public string EstadoEspaco { get; set; } = "";
    public List<int> IdsEquipamentos { get; set; } = new List<int>();
}

public class ReservaDto
{
    public int Id { get; set; }
    public int IdUtilizador { get; set; }
    // Cópia do nome e email: permite manter reservas concluídas/canceladas
    // de um cliente que entretanto foi removido (passo 3.3)
    public string NomeCliente { get; set; } = "";
    public string EmailCliente { get; set; } = "";
    public int IdEspaco { get; set; }
    public string Dia { get; set; } = "";         // "2027-01-31"
    public string HoraInicio { get; set; } = "";  // "18:00:00"
    public string HoraFim { get; set; } = "";     // "19:00:00"
    public string Estado { get; set; } = "";
}