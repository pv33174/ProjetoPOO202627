using System.Text.Json;

public class RepositorioJson
{
    private readonly string _pasta;
    private static readonly JsonSerializerOptions Opcoes = new JsonSerializerOptions { WriteIndented = true };

    public RepositorioJson(string pasta)
    {
        _pasta = pasta;
        Directory.CreateDirectory(_pasta);   // não faz nada se já existir
    }

    private string Caminho(string nomeFicheiro)
    {
        return Path.Combine(_pasta, nomeFicheiro);
    }

    // ---------- Guardar (escrita segura) ----------
    // 1) escreve para .tmp  2) copia o atual para .bak  3) substitui o original
    public void Guardar<T>(string nomeFicheiro, List<T> lista)
    {
        string destino = Caminho(nomeFicheiro);
        string tmp = destino + ".tmp";
        string bak = destino + ".bak";

        string json = JsonSerializer.Serialize(lista, Opcoes);
        File.WriteAllText(tmp, json);

        if (File.Exists(destino))
        {
            File.Copy(destino, bak, true);
        }

        File.Move(tmp, destino, true);   // true = substitui o existente
    }

    // ---------- Carregar ----------
    // Nunca lança exceção por causa do conteúdo do ficheiro: o que correr mal fica em "avisos"
    public List<T> Carregar<T>(string nomeFicheiro, List<string> avisos)
    {
        string caminho = Caminho(nomeFicheiro);
        string bak = caminho + ".bak";

        // Ficheiro inexistente: arrancar vazio e criar o ficheiro
        if (!File.Exists(caminho))
        {
            avisos.Add(nomeFicheiro + " não existe: criado vazio.");
            Guardar(nomeFicheiro, new List<T>());
            return new List<T>();
        }

        try
        {
            return Ler<T>(caminho);
        }
        catch (JsonException)
        {
            avisos.Add(nomeFicheiro + " está corrompido.");
            File.Copy(caminho, caminho + ".corrompido", true);   // guarda a cópia para análise

            // Tentar o .bak
            if (File.Exists(bak))
            {
                try
                {
                    List<T> recuperada = Ler<T>(bak);
                    File.Copy(bak, caminho, true);
                    avisos.Add(nomeFicheiro + " recuperado a partir do .bak.");
                    return recuperada;
                }
                catch (JsonException)
                {
                    avisos.Add(nomeFicheiro + ".bak também está corrompido.");
                }
            }

            // Sem recuperação: arrancar vazio
            avisos.Add(nomeFicheiro + ": a arrancar vazio (cópia em .corrompido).");
            Guardar(nomeFicheiro, new List<T>());
            return new List<T>();
        }
    }

    private List<T> Ler<T>(string caminho)
    {
        string json = File.ReadAllText(caminho);
        List<T> lista = JsonSerializer.Deserialize<List<T>>(json);

        if (lista == null)
            throw new JsonException("O ficheiro não contém uma lista.");

        lista.RemoveAll(x => x == null);   // remove "null" soltos dentro da lista
        return lista;
    }
}