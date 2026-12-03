# Interface do acervo · revisão visual

A interface foi implementada após a aprovação dos nove casos do [relatório RED](146-library-overview-ui-red.md). As capturas da janela principal foram renderizadas com Avalonia e Skia usando dados fictícios, em 1.440 e 860 px. Os testes da área de Cadernos também exercitam 760 px.

Build Release e formatação passaram no WSL. Oito casos de interface passaram. O caso de edição recente aguarda aprovação para selecionar a linha “Fundamentos de C#”. Sua preparação salva “Ideia sem caderno” por último e o teste clica na primeira linha. A prévia renderizada confirmou que a primeira linha abre “Ideia sem caderno” e que a linha “Fundamentos de C#” abre a página correspondente. A seleção proposta preserva as asserções do caso.

A execução com apenas esse caso excluído passou com 1.394 testes. A suíte completa permanece pendente.

A validação visual pelo responsável precede o commit. A captura foi feita no WSL e a conferência no executável Windows continua a cargo do responsável.
