public static class EquipamentosRotas
{
    public static void MapEquipamentos(this WebApplication app, Sistema sistema)
    {
        // LISTAR + PESQUISAR (filtros opcionais, "contém", sem maiúsculas)
        // Exemplos: /equipamentos   /equipamentos?tipo=bol   /equipamentos?nome=raq
        app.MapGet("/equipamentos", (string? tipo, string? nome) =>
        {
            IEnumerable<Equipamento> resultado = sistema.Equipamentos;

            if (!string.IsNullOrWhiteSpace(tipo))
                resultado = resultado.Where(e => (e.TipoEquipamento ?? "").Contains(tipo, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(nome))
                resultado = resultado.Where(e => (e.NomeEquipamento ?? "").Contains(nome, StringComparison.OrdinalIgnoreCase));

            return Results.Json(resultado.ToList());
        });

        // OBTER POR ID (útil para preencher o formulário de edição)
        app.MapGet("/equipamentos/{id:int}", (int id) =>
        {
            var eq = sistema.Equipamentos.FirstOrDefault(e => e.IdEquipamento == id);
            return eq == null
                ? Results.Json(new { erro = "Equipamento não encontrado." }, statusCode: 404)
                : Results.Json(eq);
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

            bool duplicado = sistema.Equipamentos.Any(e =>
                string.Equals(e.NomeEquipamento, d.Nome, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(e.TipoEquipamento, d.Tipo, StringComparison.OrdinalIgnoreCase));
            if (duplicado)
                return Results.Json(new { erro = "Já existe um equipamento com esse nome e tipo." }, statusCode: 409);

            int antes = sistema.Equipamentos.Count;
            sistema.AdicionarEquipamento(d.Nome, d.Tipo, d.Quantidade);

            if (sistema.Equipamentos.Count == antes)
                return Results.Json(new { erro = "Não foi possível adicionar o equipamento." }, statusCode: 400);

            return Results.Json(sistema.Equipamentos.Last());
        });

        // EDITAR (campos em falta = mantém o valor antigo)
        app.MapPut("/equipamentos/{id:int}", (int id, EditarEquipamentoPedido d) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem editar equipamentos." }, statusCode: 403);

            var encontrado = sistema.Equipamentos.FirstOrDefault(e => e.IdEquipamento == id);
            if (encontrado == null)
                return Results.Json(new { erro = "Equipamento não encontrado." }, statusCode: 404);

            int quantidade = d.Quantidade ?? -1;   // -1 = manter
            if (quantidade < -1)
                return Results.Json(new { erro = "A quantidade não pode ser negativa." }, statusCode: 400);

            string nomeFinal = string.IsNullOrWhiteSpace(d.Nome) ? encontrado.NomeEquipamento : d.Nome;
            string tipoFinal = string.IsNullOrWhiteSpace(d.Tipo) ? encontrado.TipoEquipamento : d.Tipo;

            bool duplicado = sistema.Equipamentos.Any(e =>
                e.IdEquipamento != id &&
                string.Equals(e.NomeEquipamento, nomeFinal, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(e.TipoEquipamento, tipoFinal, StringComparison.OrdinalIgnoreCase));
            if (duplicado)
                return Results.Json(new { erro = "Já existe outro equipamento com esse nome e tipo." }, statusCode: 409);

            sistema.EditarEquipamento(id, d.Nome ?? "", d.Tipo ?? "", quantidade);
            return Results.Json(encontrado);
        });

        // REMOVER
        app.MapDelete("/equipamentos/{id:int}", (int id) =>
        {
            if (!sistema.ValidarAdministrador())
                return Results.Json(new { erro = "Só administradores podem remover equipamentos." }, statusCode: 403);

            if (!sistema.Equipamentos.Any(e => e.IdEquipamento == id))
                return Results.Json(new { erro = "Equipamento não encontrado." }, statusCode: 404);

            sistema.RemoverEquipamento(id);
            return Results.Json(new { sucesso = true });
        });
    }
}

public record NovoEquipamento(string Nome, string Tipo, int Quantidade);
public record EditarEquipamentoPedido(string? Nome, string? Tipo, int? Quantidade);