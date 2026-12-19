public class Equipamento
{
    public int IdEquipamento {get; set; }
    public string NomeEquipamento {get; set; }
    public string TipoEquipamento {get; set; }
    public int QuantidadeDisponivel {get; set; }
    public string EstadoEquipamento {get; set; } = "Disponivel";

    // ------ Construtor ------
    public Equipamento (int Id, string Nome, string Tipo, int Quantidade, string Estado = "Disponivel")
    {
        IdEquipamento = Id;
        NomeEquipamento = Nome;
        TipoEquipamento = Tipo;
        QuantidadeDisponivel = Quantidade;
        EstadoEquipamento = Estado;
    }
}
