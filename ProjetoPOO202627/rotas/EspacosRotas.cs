public static class EspacosRotas
{
    public static void MapEspacos(this WebApplication app, Sistema sistema)
    {
        // LISTAR + PESQUISAR (a mesma rota, filtros opcionais)
        // Exemplos: /espacos   /espacos?tipo=pad   /espacos?tipo=padel&estado=disponivel
        app.MapGet("/espacos", (string? tipo, string? localizacao, string? estado, int? capacidadeMax) =>
        {
            IEnumerable<EspacoDesportivo> resultado = sistema.Espacos;

            if (!string.IsNullOrWhiteSpace(tipo))
                resultado = resultado.Where(e => (e.TipoEspaco ?? "").Contains(tipo, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(localizacao))
                resultado = resultado.Where(e => (e.LocalizacaoEspaco ?? "").Contains(localizacao, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(estado))
                resultado = resultado.Where(e => string.Equals(e.EstadoEspaco, estado, StringComparison.OrdinalIgnoreCase));

            // capacidadeMax = capacidade mínima pretendida (espaços que comportem pelo menos X pessoas)
            if (capacidadeMax.HasValue)
                resultado = resultado.Where(e => e.CapacidadeMax >= capacidadeMax.Value);

            return Results.Json(resultado.ToList());
        });

        // OBTER POR ID
        app.MapGet("/espacos/{id:int}", (int id) =>
        {
            var espaco = sistema.Espacos.FirstOrDefault(e => e.IdEspaco == id);
            return espaco == null
                ? Results.Json(new { erro = "Espaço não encontrado." }, statusCode: 404)
                : Results.Json(espaco);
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

            var criado = sistema.AdicionarEspaco(d.Nome, d.Tipo, d.Localizacao, d.CapacidadeMax, d.Estado);
            return criado == null
                ? Results.Json(new { erro = "Não foi possível criar o espaço." }, statusCode: 400)
                : Results.Json(criado);
        });

        // EDITAR (campos vazios = mantém o valor antigo)
        app.MapPut("/espacos/{id:int}", (int id, NovoEspaco d) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem editar espaços." }, statusCode: 403);

            if (sistema.ObterEspacoPorId(id) == null)
                return Results.Json(new { erro = "Espaço não encontrado." }, statusCode: 404);

            if (!string.IsNullOrEmpty(d.Estado) && d.Estado != "Disponivel" && d.Estado != "Indisponivel")
                return Results.Json(new { erro = "O estado tem de ser Disponivel ou Indisponivel." }, statusCode: 400);

            if (d.CapacidadeMax < 0)
                return Results.Json(new { erro = "A capacidade não pode ser negativa." }, statusCode: 400);

            sistema.EditarEspaco(id, d.Nome, d.Tipo, d.Localizacao, d.CapacidadeMax, d.Estado);
            return Results.Json(sistema.ObterEspacoPorId(id));
        });

        // REMOVER
        app.MapDelete("/espacos/{id:int}", (int id) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem remover espaços." }, statusCode: 403);

            if (sistema.ObterEspacoPorId(id) == null)
                return Results.Json(new { erro = "Espaço não encontrado." }, statusCode: 404);

            if (!sistema.RemoverEspaco(id))
                return Results.Json(new { erro = "Não é possível remover um espaço com reservas ativas." }, statusCode: 409);

            return Results.Json(new { sucesso = true });
        });

                // VER EQUIPAMENTOS DE UM ESPAÇO
        app.MapGet("/espacos/{id:int}/equipamentos", (int id) =>
        {
            var espaco = sistema.Espacos.FirstOrDefault(e => e.IdEspaco == id);
            return espaco == null
                ? Results.Json(new { erro = "Espaço não encontrado." }, statusCode: 404)
                : Results.Json(espaco.Equipamentos);
        });

        // ASSOCIAR EQUIPAMENTO A ESPAÇO
        app.MapPost("/espacos/{id:int}/equipamentos/{idEquip:int}", (int id, int idEquip) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem associar equipamentos." }, statusCode: 403);

            if (sistema.ObterEspacoPorId(id) == null)
                return Results.Json(new { erro = "Espaço não encontrado." }, statusCode: 404);

            if (!sistema.Equipamentos.Any(e => e.IdEquipamento == idEquip))
                return Results.Json(new { erro = "Equipamento não encontrado." }, statusCode: 404);

            if (!sistema.AssociarEquipamentoAEspaco(id, idEquip))
                return Results.Json(new { erro = "Esse equipamento já está associado a este espaço." }, statusCode: 409);

            return Results.Json(new { sucesso = true });
        });

        // DESASSOCIAR EQUIPAMENTO DE ESPAÇO
        app.MapDelete("/espacos/{id:int}/equipamentos/{idEquip:int}", (int id, int idEquip) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem desassociar equipamentos." }, statusCode: 403);

            if (sistema.ObterEspacoPorId(id) == null)
                return Results.Json(new { erro = "Espaço não encontrado." }, statusCode: 404);

            if (!sistema.DesassociarEquipamentoDeEspaco(id, idEquip))
                return Results.Json(new { erro = "Esse equipamento não está associado a este espaço." }, statusCode: 404);

            return Results.Json(new { sucesso = true });
        });
    }
}

public record NovoEspaco(string Nome, string Tipo, string Localizacao, int CapacidadeMax, string Estado);