# The Houses Pathfinding — Menor Caminho (BFS)
Atividade assíncrona para a matéria de Inteligência Artificial - UNEB 2026.2
Samuel Santos Figueirêdo

## Contexto
O gestor do condomínio precisa de um sistema que mostre, entre duas casas
selecionadas no mapa, o **menor caminho**. A versão anterior retornava
*algum* caminho; esta versão garante o **caminho mais curto** usando
**Busca em Largura (BFS)**.

## O que foi modificado?
Apenas **1 arquivo** foi modificado: `Pathfinder.cs` (conforme a instrução dada no classroom da matéria).

- `MapController.cs` — **inalterado** (Pelo o que entendi, ele é um `FindPath`).
- `Node.cs` — **inalterado** (representa as casas e vizinhos. Em suma, é a blocagem do level design do projeto).
- `Pathfinder.cs` — **reescrito o método `FindPath`** para BFS canônico.

A assinatura pública `List<T> FindPath(T from, T to)` foi preservada,
então nada mais no projeto precisou mudar.

---

## Requisitos do enunciado vs. implementação

### O que foi pedido explicitamente pelo professor?
1. **Usar Busca em Largura (BFS)** → implementado com `Queue<T>`.
2. **Retornar o menor caminho** entre duas casas → garantido pelo BFS.

### Mudanças necessárias para cumprir o pedido
Estas não foram citadas nominalmente, mas são **condição** para o BFS
devolver o caminho ótimo:

- `visited` é marcado no **enqueue** (não no dequeue).
  > Sem isso, um nó pode ser enfileirado várias vezes e `parents` pode
  > ser sobrescrito por um pai pior, gerando caminho **não ótimo**.
- **Retorno antecipado** ao encontrar o destino (primeira descoberta no
  BFS = caminho mais curto).
- Uso de `Queue<T>` (fila) em vez de `Stack<T>` → é o que caracteriza BFS.

### ✨ Melhorias opcionais (NÃO solicitadas)
Incluídas por robustez/legibilidade — podem ser removidas se o diff
mínimo for preferido:

- Caso especial `from == to` (retorna lista com o próprio nó).
- Extração do método auxiliar `BuildPath` (refatoração; comportamento
  idêntico ao original).
- Comentários `// [MANTIDO] / [ALTERADO] / [NOVO]` no código para
  rastrear as mudanças.

---

## Como o BFS garante o menor caminho
O BFS explora o grafo em **camadas**: primeiro todos os nós a 1 aresta
de distância, depois a 2, e assim por diante. Portanto, a **primeira vez**
que o destino é alcançado, ele está no menor número possível de arestas.

Marcar `visited` no **enqueue** (e não no dequeue) é o que garante que
cada nó tenha **um único pai** — o primeiro descoberto, que é o mais
próximo da origem.

---

## Resumo do diff (`Pathfinder.cs`)

| # | Mudança | Categoria |
|---|---|---|
| 1 | `visited` marcado no enqueue | Necessária (otimalidade) |
| 2 | `from` já entra em `visited` | Necessária (consistência) |
| 3 | Retorno antecipado ao achar `to` | Necessária (eficiência + correção) |
| 4 | Caso `from == to` | Opcional (robustez) |
| 5 | Extração de `BuildPath` | Opcional (legibilidade) |
| 6 | Comentários de rastreio | Opcional (documentação) |