public class Equipamento
{
    public int IdEquipamento {get; set; }
    public string NomeEquipamento {get; set; }
    public string TipoEquipamento {get; set; }
    public int QuantidadeDisponivel {get; set; }
    public string EstadoEquipamento {get; set; } = "Disponivel";

    // ------ Construtor ------
    // Os parâmetros têm o mesmo nome das propriedades para o JsonSerializer.Deserialize conseguir criar o objeto
    public Equipamento (int idEquipamento, string nomeEquipamento, string tipoEquipamento, int quantidadeDisponivel, string estadoEquipamento = "Disponivel")
    {
        IdEquipamento = idEquipamento;
        NomeEquipamento = nomeEquipamento;
        TipoEquipamento = tipoEquipamento;
        QuantidadeDisponivel = quantidadeDisponivel;
        EstadoEquipamento = estadoEquipamento;
    }
}
