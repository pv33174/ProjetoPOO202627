async function api(url, metodo = "GET", corpo = null) {
    const opcoes = { method: metodo, headers: { "Content-Type": "application/json" } };
    if (corpo) opcoes.body = JSON.stringify(corpo);
    const resp = await fetch(url, opcoes);
    if (!resp.ok) throw new Error("Erro " + resp.status);
    const texto = await resp.text();
    return texto ? JSON.parse(texto) : null;
}