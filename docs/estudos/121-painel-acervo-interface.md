# Interface do painel do acervo

Cadernos abre na Visão geral quando o perfil tem o leitor do acervo e nenhuma página foi aberta na sessão. A tela mostra quatro indicadores, os espaços com suas contagens, as edições recentes e as tags mais usadas. Os atalhos permitem atualizar os dados, abrir páginas sem caderno e criar uma página.

A composição acontece em LibraryWorkspaceView. O modelo da biblioteca determina se a área principal exibe a visão geral ou o editor. Voltar pela ação Visão geral usa a mesma confirmação de alterações da biblioteca. Os atalhos de espaço e Não organizadas mostram a lateral quando o próximo passo está nela.

O painel usa duas colunas quando há espaço. Em largura compacta, os cartões são empilhados e a rolagem passa a ser vertical. Os cartões usam os recursos de cor do Trama para acompanhar a paleta do aplicativo. A captura de revisão usa um perfil SQLite temporário com dados fictícios.

Veja os resultados da rodada e o estado do teste de edição recente no [relatório da interface](../reviews/147-library-overview-ui-visual.md).

O protótipo aprovado em 01/12/2026 reorganiza a hierarquia visual. Edições recentes ocupa a coluna principal. Espaços e tags ficam na coluna auxiliar. Em largura reduzida, as seções são empilhadas e a ilustração é recolhida. O cartão Não organizadas aciona o fluxo existente. Os horários relativos reaproveitam a formatação da tela Início e o horário exato aparece na dica da linha. A ilustração foi desenhada com traços do Avalonia e acompanha a paleta da aplicação.

Ao sair para a Agenda ou Início, use Cadernos na barra superior para retomar de onde parou. Se Cadernos mostrar uma página, espaço ou lista, use **Voltar ao painel** no topo. **Mostrar lateral** e **Ocultar lateral** controlam somente a navegação lateral. Se a página tiver alterações pendentes, voltar ao painel usa a confirmação já existente.
