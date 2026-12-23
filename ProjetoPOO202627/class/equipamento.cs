/// <summary>
/// Representa um equipamento desportivo, com a quantidade disponível e o respetivo estado.
/// </summary>
public class Equipamento
{
     /// <summary>
    /// Identificador único do equipamento.
    /// </summary>
    public int IdEquipamento {get; set; }

    /// <summary>
    /// Nome do equipamento.
    /// </summary>
    public string NomeEquipamento {get; set; }

    /// <summary>
    /// Tipo ou categoria do equipamento.
    /// </summary>
    public string TipoEquipamento {get; set; }

    /// <summary>
    /// Número de unidades disponíveis.
    /// </summary>
    public int QuantidadeDisponivel {get; set; }

    /// <summary>
    /// Estado atual do equipamento. Por omissão é "Disponivel".
    /// </summary>
    public string EstadoEquipamento {get; set; } = "Disponivel";

    // ------ Construtor ------
     /// <summary>
    /// Cria um novo equipamento.
    /// </summary>
    /// /// <remarks>
    /// Os nomes dos parâmetros correspondem aos das propriedades para que o
    /// JsonSerializer.Deserialize consiga criar o objeto.
    /// </remarks>
    /// <param name="idEquipamento">Identificador único do equipamento.</param>
    /// <param name="nomeEquipamento">Nome do equipamento.</param>
    /// <param name="tipoEquipamento">Tipo ou categoria do equipamento.</param>
    /// <param name="quantidadeDisponivel">Número de unidades disponíveis.</param>
    /// <param name="estadoEquipamento">Estado do equipamento (opcional; por omissão "Disponivel").</param>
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
