# Interface do painel do acervo · testes RED

Ao entrar em Cadernos sem uma página aberta, a área principal apresenta uma visão geral do acervo. A tela usa os indicadores existentes de espaços, cadernos, páginas e páginas não organizadas. Mostra também espaços, edições recentes e tags mais usadas. Abrir uma página exibe o editor. Selecionar um espaço mostra seus cadernos na lateral. A tag abre a busca exata já usada pela biblioteca.

O atalho Não organizadas mantém o acesso às páginas sem caderno. Atualizar relê os dados do perfil e as seções vazias explicam o que falta. A tela deve caber nas larguras testadas de 760 e 1.440 sem rolagem horizontal. A revisão estética ocorrerá depois da implementação, com conferência nas duas larguras.

Build Release e formatação do arquivo novo passaram no WSL. Nove casos falharam pelas referências a controles ainda ausentes, após a criação da janela e a preparação dos perfis temporários. A última suíte completa registrada tem 1.386 aprovações. Os testes da interface foram executados isoladamente.

```sh
dotnet test tests/Trama.IntegrationTests -c Release --no-build --filter FullyQualifiedName~LibraryOverviewUiTests
```

A integração deve preservar o editor e a confirmação de rascunhos ao abrir páginas. É preciso conferir também se a lateral continua acessível na largura compacta e se os estados de carregamento e falha permitem atualizar novamente. Os testes aprovados de navegação permanecem como cobertura dessas ações no modelo da tela.

A aprovação dos casos antes da implementação segue a [seção 9 do CODEX](../../CODEX.md#9-tdd-com-revisão-humana-obrigatória). O responsável fará o commit depois da validação visual. Esta rodada foi preparada e executada por um agente.
