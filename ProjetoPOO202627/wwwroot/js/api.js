async function api(url, metodo = "GET", corpo = null) {
    const opcoes = { method: metodo, headers: { "Content-Type": "application/json" } };
    if (corpo) opcoes.body = JSON.stringify(corpo);
    const resp = await fetch(url, opcoes);
    const texto = await resp.text();
    const dados = texto ? JSON.parse(texto) : null;
    if (!resp.ok) throw new Error(dados && dados.erro ? dados.erro : "Erro " + resp.status);
    return dados;
}