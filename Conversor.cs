using System.Globalization;

public static class Conversor
{
    // ---------- Utilizador ----------
    public static UtilizadorDto ParaDto(Utilizador u)
    {
        UtilizadorDto d = new UtilizadorDto();
        d.Id = u.Id;
        d.NomeUtilizador = u.NomeUtilizador;
        d.Email = u.Email;
        d.PalavraPasse = u.PalavraPasse;
        d.Tipo = (u is Cliente) ? "Cliente" : "Administrador";
        return d;
    }

    // Devolve null se o Tipo não for reconhecido
    public static Utilizador ParaObjeto(UtilizadorDto d)
    {
        if (d.Tipo == "Cliente")
            return new Cliente(d.Id, d.NomeUtilizador, d.Email, d.PalavraPasse, "cliente");

        if (d.Tipo == "Administrador")
            return new Utilizador(d.Id, d.NomeUtilizador, d.Email, d.PalavraPasse, "admin");

        return null;
    }

    // ---------- Equipamento ----------
    public static EquipamentoDto ParaDto(Equipamento e)
    {
        EquipamentoDto d = new EquipamentoDto();
        d.IdEquipamento = e.IdEquipamento;
        d.NomeEquipamento = e.NomeEquipamento;
        d.TipoEquipamento = e.TipoEquipamento;
        d.QuantidadeDisponivel = e.QuantidadeDisponivel;
        return d;
    }

    public static Equipamento ParaObjeto(EquipamentoDto d)
    {
        return new Equipamento(d.IdEquipamento, d.NomeEquipamento, d.TipoEquipamento, d.QuantidadeDisponivel);
    }

    // ---------- Espaço (os equipamentos são ligados no Sistema, pelo id) ----------
    public static EspacoDto ParaDto(EspacoDesportivo e)
    {
        EspacoDto d = new EspacoDto();
        d.IdEspaco = e.IdEspaco;
        d.NomeEspaco = e.NomeEspaco;
        d.TipoEspaco = e.TipoEspaco;
        d.LocalizacaoEspaco = e.LocalizacaoEspaco;
        d.CapacidadeMax = e.CapacidadeMax;
        d.EstadoEspaco = e.EstadoEspaco;

        foreach (Equipamento eq in e.Equipamentos)
        {
            d.IdsEquipamentos.Add(eq.IdEquipamento);
        }
        return d;
    }

    public static EspacoDesportivo ParaObjeto(EspacoDto d)
    {
        return new EspacoDesportivo(d.IdEspaco, d.NomeEspaco, d.TipoEspaco,
            d.LocalizacaoEspaco, d.CapacidadeMax, d.EstadoEspaco);
    }

    // ---------- Reserva (guarda ids e texto ISO) ----------
    public static ReservaDto ParaDto(Reserva r)
    {
        ReservaDto d = new ReservaDto();
        d.Id = r.Id;
        d.IdUtilizador = r.Cliente.Id;
        d.NomeCliente = r.Cliente.NomeUtilizador;
        d.EmailCliente = r.Cliente.Email;
        d.IdEspaco = r.Espaco.IdEspaco;
        d.Dia = r.Dia.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        d.HoraInicio = r.HoraInicio.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture);
        d.HoraFim = r.HoraFim.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture);
        d.Estado = r.Estado;
        return d;
    }

    public static bool TentarLerData(string texto, out DateTime dia)
    {
        return DateTime.TryParseExact(texto, "yyyy-MM-dd",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out dia);
    }

    public static bool TentarLerHora(string texto, out TimeSpan hora)
    {
        return TimeSpan.TryParseExact(texto, new string[] { @"hh\:mm\:ss", @"hh\:mm" },
            CultureInfo.InvariantCulture, out hora);
    }
}