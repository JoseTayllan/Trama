# Estado e navegação do painel do acervo

O painel usa o mesmo perfil local da biblioteca. O [leitor de indicadores](119-painel-acervo-consulta-implementada.md) fornece as contagens e tags. O leitor de páginas recentes fornece as três últimas edições registradas.

No [LibraryViewModel.Overview.cs](../../src/Trama.Desktop/ViewModels/LibraryViewModel.Overview.cs), o estado expõe carregamento, erro, indicadores e páginas recentes. A atualização reúne as duas leituras antes de publicar o resultado. Se uma leitura falhar, a interface poderá informar o erro e aproveitar o último resultado completo. As duas consultas usam transações separadas. Uma edição concorrente entre elas pode aparecer em apenas uma parte do resumo até a próxima atualização.

Abrir um espaço recarrega o catálogo e seleciona pelo ID. Abrir uma página recente resolve sua localização atual, inclusive após uma movimentação. A biblioteca pede confirmação quando a troca pode descartar edições. Cancelar conserva a instância do editor. Clicar na página já aberta reutiliza essa instância e conserva os estados de undo e salvamento automático.

A ação de tag normaliza o valor e usa a busca exata existente. Depois da busca, o campo textual fica limpo e o filtro mostra a tag selecionada. O rascunho continua no editor até o usuário realmente abrir outro resultado.

Os nove testes exercitam essas ações por meio da composição do desktop e de perfis temporários. A tela e o acionamento dos atalhos na interface fazem parte da próxima entrega. [Relatório de verificação](../reviews/145-library-overview-navigation-green.md)

Para estudar, compare atualizar o painel, pesquisar por tag e abrir uma página. Em qual dessas ações a biblioteca precisa confirmar uma troca de editor?
