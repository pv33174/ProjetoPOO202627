public class Reserva
{
    public int Id { get; set; }
    public Cliente Cliente { get; set; }
    public EspacoDesportivo Espaco { get; set; }
    public DateTime Dia { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFim { get; set; }
    public string Estado { get; set; }

    //Construtor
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