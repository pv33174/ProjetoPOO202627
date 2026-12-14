document.addEventListener("DOMContentLoaded", () => {
    const div = document.getElementById("menu");
    if (!div) return;
    div.innerHTML = `
        <nav>
            <a href="index.html">Início</a>
            <a href="espacos.html">Espaços</a>
            <a href="equipamentos.html">Equipamentos</a>
            <a href="minhas-reservas.html">Minhas Reservas</a>
            <a href="perfil.html">Perfil</a>
            <a href="gestao-reservas.html">Gestão Reservas</a>
            <a href="utilizadores.html">Utilizadores</a>
            <a href="relatorios.html">Relatórios</a>
        </nav>`;
});