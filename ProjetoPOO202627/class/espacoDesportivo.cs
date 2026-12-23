/// <summary>
/// Representa um espaço desportivo e os equipamentos que lhe estão associados.
/// </summary>
public class EspacoDesportivo
{
    /// <summary>
    /// Identificador único do espaço.
    /// </summary>
    public int IdEspaco{get; set; }

    /// <summary>
    /// Nome do espaço.
    /// </summary>
    public string NomeEspaco{get; set; }

    /// <summary>
    /// Tipo ou categoria do espaço.
    /// </summary>
    public string TipoEspaco{get; set; }

    /// <summary>
    /// Localização do espaço.
    /// </summary>
    public string LocalizacaoEspaco{get; set; }

    /// <summary>
    /// Capacidade máxima do espaço, em número de pessoas.
    /// </summary>
    public int CapacidadeMax{get; set; }

    /// <summary>
    /// Estado atual do espaço.
    /// </summary>
    public string EstadoEspaco{get; set; }

    /// <summary>
    /// Lista de equipamentos associados ao espaço.
    /// </summary>
    public List<Equipamento> Equipamentos {get; set; } 
    
    /// <summary>
    /// Cria um novo espaço desportivo, inicialmente sem equipamentos.
    /// </summary>
    /// <remarks>
    /// Os nomes dos parâmetros correspondem aos das propriedades para que o
    /// JsonSerializer.Deserialize consiga criar o objeto.
    /// </remarks>
    /// <param name="idEspaco">Identificador único do espaço.</param>
    /// <param name="nomeEspaco">Nome do espaço.</param>
    /// <param name="tipoEspaco">Tipo ou categoria do espaço.</param>
    /// <param name="localizacaoEspaco">Localização do espaço.</param>
    /// <param name="capacidadeMax">Capacidade máxima, em número de pessoas.</param>
    /// <param name="estadoEspaco">Estado atual do espaço.</param>

    // Os parâmetros têm o mesmo nome das propriedades para o JsonSerializer.Deserialize conseguir criar o objeto
    public EspacoDesportivo (int idEspaco, string nomeEspaco, string tipoEspaco, string localizacaoEspaco, int capacidadeMax, string estadoEspaco)
    {
        IdEspaco = idEspaco;
        NomeEspaco = nomeEspaco;
        TipoEspaco = tipoEspaco;
        LocalizacaoEspaco = localizacaoEspaco;
        CapacidadeMax = capacidadeMax;
        EstadoEspaco = estadoEspaco;
        Equipamentos = new List<Equipamento>();
    }
}