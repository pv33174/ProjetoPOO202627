
/// <summary>
/// Define as rotas da API relacionadas com a gestão de espaços desportivos e dos seus equipamentos.
/// </summary>

public static class EspacosRotas
{

    /// <summary>
    /// Mapeia todos os endpoints HTTP para operações sobre espaços desportivos e associação de equipamentos.
    /// </summary>
    /// 
    /// <param name="app">Aplicação web onde as rotas serão registadas.</param>
    /// <param name="sistema">Instância do sistema que contém os dados e a lógica de negócio.</param>

    public static void MapEspacos(this WebApplication app, Sistema sistema)
    {
        // LISTAR + PESQUISAR (filtros opcionais)
        // Exemplos: /espacos   /espacos?tipo=pad   /espacos?tipo=padel&estado=disponivel
        app.MapGet("/espacos", (string? tipo, string? localizacao, string? estado, int? capacidadeMax) =>
        {
            List<EspacoDesportivo> resultado = new List<EspacoDesportivo>();

            foreach (EspacoDesportivo e in sistema.Espacos)
            {
                bool corresponde = true;

                if (!string.IsNullOrWhiteSpace(tipo) &&
                    !e.TipoEspaco.ToLower().Contains(tipo.ToLower()))
                {
                    corresponde = false;
                }

                if (!string.IsNullOrWhiteSpace(localizacao) &&
                    !e.LocalizacaoEspaco.ToLower().Contains(localizacao.ToLower()))
                {
                    corresponde = false;
                }

                if (!string.IsNullOrWhiteSpace(estado) &&
                    e.EstadoEspaco.ToLower() != estado.ToLower())
                {
                    corresponde = false;
                }

                // capacidadeMax = capacidade mínima pretendida
                if (capacidadeMax.HasValue && e.CapacidadeMax < capacidadeMax.Value)
                {
                    corresponde = false;
                }

                if (corresponde)
                {
                    resultado.Add(e);
                }
            }

            return Results.Json(resultado);
        });

        // OBTER POR ID
        app.MapGet("/espacos/{id:int}", (int id) =>
        {
            EspacoDesportivo espaco = ProcurarPorId(sistema, id);

            if (espaco == null)
                throw new EspacoInexistenteException("Espaço não encontrado.");

            return Results.Json(espaco);
        });

        // ADICIONAR
        app.MapPost("/espacos", (NovoEspaco d) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem adicionar espaços." }, statusCode: 403);

            if (string.IsNullOrWhiteSpace(d.Nome) || string.IsNullOrWhiteSpace(d.Tipo) || string.IsNullOrWhiteSpace(d.Localizacao))
                return Results.Json(new { erro = "Nome, tipo e localização são obrigatórios." }, statusCode: 400);

            if (d.CapacidadeMax <= 0)
                return Results.Json(new { erro = "A capacidade tem de ser maior que 0." }, statusCode: 400);

            if (d.Estado != "Disponivel" && d.Estado != "Indisponivel")
                return Results.Json(new { erro = "O estado tem de ser Disponivel ou Indisponivel." }, statusCode: 400);

            EspacoDesportivo criado = sistema.AdicionarEspaco(d.Nome, d.Tipo, d.Localizacao, d.CapacidadeMax, d.Estado);
            if (criado == null)
                return Results.Json(new { erro = "Não foi possível criar o espaço." }, statusCode: 400);

            return Results.Json(criado);
        });

        // EDITAR (campos vazios = mantém o valor antigo)
        app.MapPut("/espacos/{id:int}", (int id, NovoEspaco d) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem editar espaços." }, statusCode: 403);

            EspacoDesportivo espaco = ProcurarPorId(sistema, id);
            if (espaco == null)
                throw new EspacoInexistenteException("Espaço não encontrado.");

            if (!string.IsNullOrEmpty(d.Estado) && d.Estado != "Disponivel" && d.Estado != "Indisponivel")
                return Results.Json(new { erro = "O estado tem de ser Disponivel ou Indisponivel." }, statusCode: 400);

            if (d.CapacidadeMax < 0)
                return Results.Json(new { erro = "A capacidade não pode ser negativa." }, statusCode: 400);

            sistema.EditarEspaco(id, d.Nome, d.Tipo, d.Localizacao, d.CapacidadeMax, d.Estado);
            return Results.Json(espaco);
        });

        // REMOVER
        app.MapDelete("/espacos/{id:int}", (int id) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem remover espaços." }, statusCode: 403);

            if (ProcurarPorId(sistema, id) == null)
                throw new EspacoInexistenteException("Espaço não encontrado.");

            if (!sistema.RemoverEspaco(id))
                return Results.Json(new { erro = "Não é possível remover um espaço com reservas ativas." }, statusCode: 409);

            return Results.Json(new { sucesso = true });
        });

        // VER EQUIPAMENTOS DE UM ESPAÇO
        app.MapGet("/espacos/{id:int}/equipamentos", (int id) =>
        {
            EspacoDesportivo espaco = ProcurarPorId(sistema, id);

            if (espaco == null)
                throw new EspacoInexistenteException("Espaço não encontrado.");

            return Results.Json(espaco.Equipamentos);
        });

        // ASSOCIAR EQUIPAMENTO A ESPAÇO
        app.MapPost("/espacos/{id:int}/equipamentos/{idEquip:int}", (int id, int idEquip) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem associar equipamentos." }, statusCode: 403);

            if (ProcurarPorId(sistema, id) == null)
                throw new EspacoInexistenteException("Espaço não encontrado.");

            bool equipamentoExiste = false;
            foreach (Equipamento e in sistema.Equipamentos)
            {
                if (e.IdEquipamento == idEquip)
                {
                    equipamentoExiste = true;
                    break;
                }
            }

            if (!equipamentoExiste)
                throw new EquipamentoInexistenteException("Equipamento não encontrado.");

            if (!sistema.AssociarEquipamentoAEspaco(id, idEquip))
                return Results.Json(new { erro = "Esse equipamento já está associado a este espaço." }, statusCode: 409);

            return Results.Json(new { sucesso = true });
        });

        // DESASSOCIAR EQUIPAMENTO DE ESPAÇO
        app.MapDelete("/espacos/{id:int}/equipamentos/{idEquip:int}", (int id, int idEquip) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem desassociar equipamentos." }, statusCode: 403);

            if (ProcurarPorId(sistema, id) == null)
                throw new EspacoInexistenteException("Espaço não encontrado.");

            if (!sistema.DesassociarEquipamentoDeEspaco(id, idEquip))
                return Results.Json(new { erro = "Esse equipamento não está associado a este espaço." }, statusCode: 404);

            return Results.Json(new { sucesso = true });
        });
    }



    /// <summary>
    /// Procura um espaço desportivo pelo seu identificador único.
    /// </summary>
    /// 
    /// <param name="sistema">Instância do sistema onde a pesquisa será efetuada.</param>
    /// <param name="id">Identificador do espaço desportivo a procurar.</param>
    /// 
    /// <returns>O espaço desportivo encontrado, ou <c>null</c> caso não exista.</returns>


    // Procura um espaço pelo id (devolve null se não existir)
    // Procura um espaço pelo id (devolve null se não existir)
    private static EspacoDesportivo ProcurarPorId(Sistema sistema, int id)
    {
        foreach (EspacoDesportivo e in sistema.Espacos)
        {
            if (e.IdEspaco == id)
            {
                return e;
            }
        }
        return null;
    }
}


/// <summary>
/// Representa os dados recebidos em JSON para criar ou editar um espaço desportivo.
/// </summary>

// Classe que recebe o JSON enviado pela página
public class NovoEspaco
{

    /// <summary> Nome do espaço desportivo. </summary>
    public string Nome { get; set; } = "";

    /// <summary> Tipo ou modalidade do espaço desportivo. </summary>
    public string Tipo { get; set; } = "";

    /// <summary> Localização do espaço desportivo. </summary>
    public string Localizacao { get; set; } = "";

    /// <summary> Capacidade máxima de pessoas permitida no espaço. </summary>
    public int CapacidadeMax { get; set; }

    /// <summary> Estado atual do espaço (Disponivel ou Indisponivel). </summary>
    public string Estado { get; set; } = "";
}