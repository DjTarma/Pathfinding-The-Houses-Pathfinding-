using System.Collections.Generic;

public class Pathfinder<T>
{
    readonly Dictionary<T, HashSet<T>> map;

    public Pathfinder(Dictionary<T, HashSet<T>> map)
    {
        this.map = map;
    }

    public string PathAsString(T from, T to)
    {
        var pathAsString = string.Empty;
        var path = FindPath(from, to);

        if (path != null)
        {
            path.ForEach(t => pathAsString += $"{t} ");
            return pathAsString;
        }
        else
        {
            return "path not possible";
        }
    }

    // =====================================================================
    // ALTERAÇÃO PRINCIPAL: FindPath reescrito como BFS canônico.
    // Objetivo: garantir que o caminho retornado seja sempre o de menor número de casas (arestas) entre "from" e "to".
    //
    // Todas as mudanças que foram feitas em relação à versão original (melhorias solicitadas):
    //   1) "visited" agora é marcado no momento de ENFILEIRAR o nó
    //      (antes era marcado no DEQUEUE, permitindo que o mesmo nó
    //      fosse enfileirado várias vezes e tivesse o "parents"
    //      sobrescrito por um pai pior -> caminho podia não ser ótimo).
    //   2) "from" já entra em "visited" antes do loop.
    //   3) Retorno antecipado ao encontrar "to" (economiza processamento).
    //   4) Caso especial from == to tratado (retorna lista com o próprio nó).
    //   5) Reconstrução do caminho extraída para o método BuildPath,
    //      deixando o FindPath mais legível.
    //   6) Comentários explicando cada etapa do BFS.
    //
    // Observação: o uso de Queue<T> (fila) já caracteriza BFS — mantido.
    // O que faltava era o controle correto de visitados/pais para que o
    // BFS garanta o MENOR CAMINHO, conforme pedido no enunciado.
    // =====================================================================
    public List<T> FindPath(T from, T to)
    {
        // [MANTIDO] Validação de existência dos nós no grafo.
        if (!map.ContainsKey(from) || !map.ContainsKey(to))
        {
            return null;
        }

        // [NOVO] Caso trivial: origem == destino.
        // Sem isso, o loop de reconstrução abaixo entraria em caso especial.
        if (from.Equals(to))
        {
            return new List<T> { from };
        }

        // [ALTERADO] "visited" já nasce com "from".
        // Antes: visited.Add(current) era feito no DEQUEUE.
        // Agora: marcamos no ENQUEUE (padrão correto de BFS).
        var visited = new HashSet<T> { from };

        // [MANTIDO] "parents" guarda de onde cada nó foi descoberto,
        // permitindo reconstruir o caminho ao final.
        var parents = new Dictionary<T, T>();

        // [MANTIDO] Fila -> Busca em Largura (BFS).
        var toVisit = new Queue<T>();
        toVisit.Enqueue(from);

        while (toVisit.Count > 0)
        {
            var current = toVisit.Dequeue();

            foreach (var neighbor in map[current])
            {
                // [ALTERADO] Pula quem já foi visitado (marcado no enqueue).
                // Antes: só se checava "visited.Contains(neighbor)"; um nó
                // podia ser enfileirado N vezes antes de ser visitado.
                if (visited.Contains(neighbor)) continue;

                // [ALTERADO] Marca como visitado ANTES de enfileirar.
                // Isso é o que garante a otimalidade do BFS: cada nó tem
                // exatamente UM pai, e é o primeiro (logo, o mais próximo
                // da origem em número de arestas).
                visited.Add(neighbor);
                parents[neighbor] = current;
                toVisit.Enqueue(neighbor);

                // [NOVO] Retorno antecipado: como o BFS explora em camadas,
                // o primeiro momento em que encontramos "to" é pelo caminho
                // mais curto possível.
                if (neighbor.Equals(to))
                {
                    return BuildPath(parents, from, to);
                }
            }
        }

        // [MANTIDO] Se saiu do loop sem achar "to", é inalcançável.
        return null;
    }

    // [NOVO] Método auxiliar que reconstrói o caminho a partir do
    // dicionário "parents". Extraído do FindPath original para clareza.
    List<T> BuildPath(Dictionary<T, T> parents, T from, T to)
    {
        var path = new List<T>();
        var node = to;

        while (!node.Equals(from))
        {
            path.Add(node);
            node = parents[node];
        }

        path.Add(from);
        path.Reverse();

        return path;
    }
}