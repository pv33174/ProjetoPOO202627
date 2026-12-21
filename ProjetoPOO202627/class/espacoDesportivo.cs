public class EspacoDesportivo
{
    public int IdEspaco{get; set; }
    public string NomeEspaco{get; set; }
    public string TipoEspaco{get; set; }
    public string LocalizacaoEspaco{get; set; }
    public int CapacidadeMax{get; set; }
    public string EstadoEspaco{get; set; }
    public List<Equipamento> Equipamentos {get; set; } 
    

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