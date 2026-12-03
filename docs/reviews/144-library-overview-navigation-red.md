# Painel do acervo · testes de estado e navegação

O responsável confirmou em 25/11/2026 o commit e o Verify da consulta dos indicadores. Esta etapa especifica o comportamento que a tela do painel usará.

- A atualização lê o resumo e as páginas recentes no perfil atual, aceita um acervo vazio e sinaliza falha de leitura. O rascunho permanece no mesmo editor enquanto os indicadores são consultados.
- A navegação seleciona o espaço por ID e usa a localização atual da página, mesmo após uma movimentação.
- Cancelar a troca preserva o editor, o texto e a seleção. Selecionar a página que já está aberta retorna ao mesmo editor sem pedir confirmação, mantendo seu histórico e seu salvamento automático.
- Selecionar uma tag abre a busca exata com o filtro normalizado e preserva o rascunho. A abertura de um resultado usa o fluxo existente de confirmação.

Os nove casos usam perfis temporários e a composição real. O build Release e a verificação de formatação do arquivo novo passaram no WSL. Os nove casos falharam na asserção que verifica a existência de cada ação no LibraryViewModel. A preparação de dados foi concluída. A última base completa registrada tem 1.377 testes aprovados e o responsável confirmou o Verify do commit anterior. A suíte completa será executada após a implementação.

```sh
dotnet build Trama.slnx -c Release --no-restore --verbosity quiet
dotnet format Trama.slnx --verify-no-changes --no-restore --include tests/Trama.IntegrationTests/Knowledge/LibraryOverviewNavigationTests.cs
dotnet test tests/Trama.IntegrationTests -c Release --no-build --filter FullyQualifiedName~LibraryOverviewNavigationTests
```

O principal risco para a implementação é substituir o editor antes de confirmar a navegação ou publicar um resumo com apenas parte da atualização. As ações propostas reaproveitam os leitores e a navegação existentes. O caso de histórico e salvamento automático verifica a identidade do editor, que contém esses estados. A integração com a interface terá testes próprios.

A aprovação da especificação antes da implementação segue a [seção 9 do CODEX](../../CODEX.md#9-tdd-com-revisão-humana-obrigatória). Foi usado um agente, com uma rodada de preparação e uma execução dos casos novos.
