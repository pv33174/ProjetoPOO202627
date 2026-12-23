/// <summary>
/// Representa a reserva de um espaço desportivo por um cliente, num determinado dia e horário.
/// </summary>
public class Reserva
{
    /// <summary>
    /// Identificador único da reserva.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Cliente que fez a reserva.
    /// </summary>
    public Cliente Cliente { get; set; }

    /// <summary>
    /// Espaço desportivo reservado.
    /// </summary>
    public EspacoDesportivo Espaco { get; set; }

    /// <summary>
    /// Dia da reserva.
    /// </summary>
    public DateTime Dia { get; set; }

    /// <summary>
    /// Hora de início da reserva.
    /// </summary>
    public TimeSpan HoraInicio { get; set; }

    /// <summary>
    /// Hora de fim da reserva.
    /// </summary>
    public TimeSpan HoraFim { get; set; }

    /// <summary>
    /// Estado atual da reserva (ex.: "Confirmada" ou "Concluída").
    /// </summary>
    public string Estado { get; set; }

    //Construtor
    /// <summary>
    /// Cria uma nova reserva.
    /// </summary>
    /// <remarks>
    /// Os nomes dos parâmetros correspondem aos das propriedades para que o
    /// JsonSerializer.Deserialize consiga criar o objeto.
    /// </remarks>
    /// <param name="id">Identificador único da reserva.</param>
    /// <param name="cliente">Cliente que faz a reserva.</param>
    /// <param name="espaco">Espaço desportivo a reservar.</param>
    /// <param name="dia">Dia da reserva.</param>
    /// <param name="horaInicio">Hora de início.</param>
    /// <param name="horaFim">Hora de fim.</param>
    /// <param name="estado">Estado da reserva.</param>
    // Os parâmetros têm o mesmo nome das propriedades para o JsonSerializer.Deserialize conseguir criar o objeto
    public Reserva(int id, Cliente cliente, EspacoDesportivo espaco, DateTime dia, TimeSpan horaInicio, TimeSpan horaFim, string estado)
    {
        Id = id;
        Cliente = cliente;
        Espaco = espaco;
        Dia = dia;
        HoraInicio = horaInicio;
        HoraFim = horaFim;
        Estado = estado;
    }
}