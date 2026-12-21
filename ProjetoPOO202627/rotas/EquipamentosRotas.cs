public static class EquipamentosRotas
{
    public static void MapEquipamentos(this WebApplication app, Sistema sistema)
    {
        // LISTAR + PESQUISAR (filtros opcionais, "contém", sem maiúsculas)
        // Exemplos: /equipamentos   /equipamentos?tipo=bol   /equipamentos?nome=raq
        app.MapGet("/equipamentos", (string? tipo, string? nome) =>
        {
            List<Equipamento> resultado = new List<Equipamento>();

            foreach (Equipamento e in sistema.Equipamentos)
            {
                bool corresponde = true;

                if (!string.IsNullOrWhiteSpace(tipo) &&
                    !e.TipoEquipamento.ToLower().Contains(tipo.ToLower()))
                {
                    corresponde = false;
                }

                if (!string.IsNullOrWhiteSpace(nome) &&
                    !e.NomeEquipamento.ToLower().Contains(nome.ToLower()))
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
        app.MapGet("/equipamentos/{id:int}", (int id) =>
        {
            Equipamento encontrado = ProcurarPorId(sistema, id);

            if (encontrado == null)
                return Results.Json(new { erro = "Equipamento não encontrado." }, statusCode: 404);

            return Results.Json(encontrado);
        });

        // ADICIONAR
        app.MapPost("/equipamentos", (NovoEquipamento d) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem adicionar equipamentos." }, statusCode: 403);

            if (string.IsNullOrWhiteSpace(d.Nome))
                return Results.Json(new { erro = "O nome do equipamento é obrigatório." }, statusCode: 400);

            if (string.IsNullOrWhiteSpace(d.Tipo))
                return Results.Json(new { erro = "O tipo do equipamento é obrigatório." }, statusCode: 400);

            if (d.Quantidade <= 0)
                return Results.Json(new { erro = "A quantidade tem de ser superior a zero." }, statusCode: 400);

            // NOVO: o estado só pode ser Disponivel ou Indisponivel
            if (d.Estado != "Disponivel" && d.Estado != "Indisponivel")
                return Results.Json(new { erro = "O estado tem de ser Disponivel ou Indisponivel." }, statusCode: 400);

            // NOVO: se foi indicado um espaço (0 = nenhum), ele tem de existir
            if (d.IdEspaco < 0)
                return Results.Json(new { erro = "O espaço indicado é inválido." }, statusCode: 400);

            if (d.IdEspaco > 0 && ProcurarEspaco(sistema, d.IdEspaco) == null)
                return Results.Json(new { erro = "Espaço não encontrado." }, statusCode: 404);

            // Evitar duplicados (mesmo nome e tipo)
            foreach (Equipamento e in sistema.Equipamentos)
            {
                if (e.NomeEquipamento.ToLower() == d.Nome.ToLower() &&
                    e.TipoEquipamento.ToLower() == d.Tipo.ToLower())
                {
                    return Results.Json(new { erro = "Já existe um equipamento com esse nome e tipo." }, statusCode: 409);
                }
            }

            int antes = sistema.Equipamentos.Count;
            sistema.AdicionarEquipamento(d.Nome, d.Tipo, d.Quantidade);

            if (sistema.Equipamentos.Count == antes)
                return Results.Json(new { erro = "Não foi possível adicionar o equipamento." }, statusCode: 400);

            // O equipamento novo é o último da lista
            Equipamento criado = sistema.Equipamentos[sistema.Equipamentos.Count - 1];
            criado.EstadoEquipamento = d.Estado;   // NOVO
            LigarAoEspaco(sistema, criado, d.IdEspaco);   // NOVO
            return Results.Json(criado);
        });

        // EDITAR (campos em falta = mantém o valor antigo)
        app.MapPut("/equipamentos/{id:int}", (int id, EditarEquipamentoPedido d) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem editar equipamentos." }, statusCode: 403);

            Equipamento encontrado = ProcurarPorId(sistema, id);
            if (encontrado == null)
                return Results.Json(new { erro = "Equipamento não encontrado." }, statusCode: 404);

            // -1 = manter a quantidade atual
            int quantidade = -1;
            if (d.Quantidade.HasValue)
            {
                quantidade = d.Quantidade.Value;
            }

            if (quantidade < -1)
                return Results.Json(new { erro = "A quantidade não pode ser negativa." }, statusCode: 400);

            // NOVO: se vier um estado, tem de ser válido (vazio = mantém)
            if (!string.IsNullOrWhiteSpace(d.Estado) &&
                d.Estado != "Disponivel" && d.Estado != "Indisponivel")
                return Results.Json(new { erro = "O estado tem de ser Disponivel ou Indisponivel." }, statusCode: 400);

            // NOVO: se vier um espaço (0 = tirar do espaço), tem de existir
            if (d.IdEspaco.HasValue && d.IdEspaco.Value < 0)
                return Results.Json(new { erro = "O espaço indicado é inválido." }, statusCode: 400);

            if (d.IdEspaco.HasValue && d.IdEspaco.Value > 0 &&
                ProcurarEspaco(sistema, d.IdEspaco.Value) == null)
                return Results.Json(new { erro = "Espaço não encontrado." }, statusCode: 404);

            string nomeFinal = encontrado.NomeEquipamento;
            if (!string.IsNullOrWhiteSpace(d.Nome))
            {
                nomeFinal = d.Nome;
            }

            string tipoFinal = encontrado.TipoEquipamento;
            if (!string.IsNullOrWhiteSpace(d.Tipo))
            {
                tipoFinal = d.Tipo;
            }

            // Evitar duplicados (outro equipamento com o mesmo nome e tipo)
            foreach (Equipamento e in sistema.Equipamentos)
            {
                if (e.IdEquipamento != id &&
                    e.NomeEquipamento.ToLower() == nomeFinal.ToLower() &&
                    e.TipoEquipamento.ToLower() == tipoFinal.ToLower())
                {
                    return Results.Json(new { erro = "Já existe outro equipamento com esse nome e tipo." }, statusCode: 409);
                }
            }

            sistema.EditarEquipamento(id, d.Nome, d.Tipo, quantidade);

            // NOVO: guardar o estado
            if (!string.IsNullOrWhiteSpace(d.Estado))
            {
                encontrado.EstadoEquipamento = d.Estado;
            }

            // NOVO: mudar o equipamento de espaço (se vier idEspaco)
            if (d.IdEspaco.HasValue)
            {
                LigarAoEspaco(sistema, encontrado, d.IdEspaco.Value);
            }

            return Results.Json(encontrado);
        });

        // REMOVER
        app.MapDelete("/equipamentos/{id:int}", (int id) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem remover equipamentos." }, statusCode: 403);

            if (ProcurarPorId(sistema, id) == null)
                return Results.Json(new { erro = "Equipamento não encontrado." }, statusCode: 404);

            // NOVO: tirar o equipamento de todos os espaços antes de o remover
            foreach (EspacoDesportivo es in sistema.Espacos)
            {
                es.Equipamentos.RemoveAll(q => q.IdEquipamento == id);
            }

            sistema.RemoverEquipamento(id);
            return Results.Json(new { sucesso = true });
        });
    }

    // NOVO: procura um espaço pelo id (devolve null se não existir)
    private static EspacoDesportivo ProcurarEspaco(Sistema sistema, int idEspaco)
    {
        foreach (EspacoDesportivo es in sistema.Espacos)
        {
            if (es.IdEspaco == idEspaco)
            {
                return es;
            }
        }
        return null;
    }

    // NOVO: põe o equipamento num espaço. idEspaco = 0 tira-o de todos os espaços.
    // Um equipamento fica no máximo num espaço.
    private static void LigarAoEspaco(Sistema sistema, Equipamento equipamento, int idEspaco)
    {
        foreach (EspacoDesportivo es in sistema.Espacos)
        {
            es.Equipamentos.RemoveAll(q => q.IdEquipamento == equipamento.IdEquipamento);
        }

        if (idEspaco > 0)
        {
            EspacoDesportivo destino = ProcurarEspaco(sistema, idEspaco);
            if (destino != null)
            {
                destino.Equipamentos.Add(equipamento);
            }
        }

        // A ligação é feita depois de o Sistema guardar, por isso guarda-se outra vez
        sistema.GuardarDados();
    }

    // Procura um equipamento pelo id (devolve null se não existir)
    private static Equipamento ProcurarPorId(Sistema sistema, int id)
    {
        foreach (Equipamento e in sistema.Equipamentos)
        {
            if (e.IdEquipamento == id)
            {
                return e;
            }
        }
        return null;
    }
}

// Classes que recebem o JSON enviado pela página
public class NovoEquipamento
{
    public string Nome { get; set; } = "";
    public string Tipo { get; set; } = "";
    public int Quantidade { get; set; }
    public string Estado { get; set; } = "Disponivel";   // NOVO
    public int IdEspaco { get; set; } = 0;                // NOVO: 0 = sem espaço
}

public class EditarEquipamentoPedido
{
    public string Nome { get; set; } = "";
    public string Tipo { get; set; } = "";
    public int? Quantidade { get; set; }   // se não vier, mantém a quantidade
    public string Estado { get; set; } = "";   // NOVO: se não vier, mantém o estado
    public int? IdEspaco { get; set; }         // NOVO: se não vier, mantém o espaço (0 = tirar do espaço)
}