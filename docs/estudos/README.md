# Central de estudos do Trama

Esta central reúne as explicações das decisões e do código construído no projeto. A proposta é estudar engenharia de software a partir de exemplos reais do Trama, ligando cada conceito aos arquivos que o demonstram.

O [README principal](../../README.md) explica como preparar e executar o aplicativo. O [CODEX](../../CODEX.md) define as convenções e o fluxo de trabalho. Esta pasta explica **por que as partes existem, como se conectam e o que ainda falta construir**.

Os procedimentos de ambiente e distribuição ficam separados na [central de operação](../operacao/README.md), com guias de WSL, publicação Windows e PDF para os testadores.

## Trilha de leitura

| Ordem | Material | O que estudar |
| --- | --- | --- |
| 124 | [Janela de Aparência](124-janela-de-aparencia.md) | Diálogo, recursos dinâmicos e isolamento por perfil |
| 123 | [Editor de Aparência](123-editor-de-aparencia.md) | Rascunho, prévia, persistência e falhas de aplicação |
| 122 | [Preferências de Aparência](122-preferencias-de-aparencia.md) | Arquivo por perfil, gravação por substituição e recuperação do padrão |
| 121 | [Interface do painel do acervo](121-painel-acervo-interface.md) | Entrada em Cadernos, atalhos e adaptação à largura da janela |
| 120 | [Estado e navegação do painel](120-painel-acervo-navegacao.md) | Atualização dos indicadores, atalhos e proteção de rascunhos |
| 119 | [Painel do acervo: consulta implementada](119-painel-acervo-consulta-implementada.md) | SQLite somente leitura, transação consistente, agregações e 1.377 testes aprovados |
| 118 | [Painel do acervo: consulta](118-painel-acervo-consulta-especificacao.md) | Totais, espaços e tags; lixeira, identidades, perfis e TDD antes da interface |
| 1 | [Arquitetura e fundação](01-arquitetura-e-fundacao.md) | Camadas, MVVM, injeção de dependências, contratos, SQLite e comandos |
| 2 | [Primeira nota e TDD](02-primeira-nota-e-tdd.md) | Especificação executável, RED e GREEN, validação e tratamento de falhas |
| 3 | [SQLite migrações e durabilidade](03-sqlite-migracoes-e-durabilidade.md) | Testes em disco, esquema, migrações e limites do RED atual |
| 4 | [Repositório contratos e erros](04-repositorio-contratos-e-erros.md) | Escrita e consulta por EF Core, falhas, cancelamento e GREEN do adaptador |
| 5 | [Diretório e inicialização local](05-inicializacao-local.md) | Política de caminho e preparação do banco implementadas e testadas |
| 6 | [Editor e composição do desktop](06-editor-e-composicao.md) | Primeiro editor conectado ao SQLite, com sete casos aprovados |
| 7 | [Temas e interface](07-temas-e-interface.md) | Recursos semânticos, refinamento visual e preparação para paletas personalizadas |
| 8 | [Caderno em blocos](08-caderno-em-blocos.md) | Rascunho implementado em memória, identidade, ordem e preservação dos blocos |
| 9 | [Persistência do caderno e anexos](09-persistencia-do-caderno-e-anexos.md) | Migração, transação, reabertura e importação local de imagens implementadas nos adaptadores |
| 10 | [Especificação do editor contínuo](10-editor-continuo-do-caderno.md) | Histórico dos testes e das decisões aprovadas antes da implementação |
| 11 | [Interface do caderno implementada](11-interface-do-caderno-implementada.md) | Uso, bindings, casos de uso, sintaxe, recursos de imagem e limites atuais |
| 12 | [Espaços, cadernos e páginas](12-espacos-cadernos-e-paginas.md) | Catálogo persistente, movimentação, páginas não organizadas e compatibilidade implementados |
| 13 | [Especificação da navegação](13-navegacao-da-biblioteca.md) | Planejamento aprovado e histórico RED da biblioteca e dos rascunhos |
| 14 | [Biblioteca visual implementada](14-biblioteca-visual-implementada.md) | Uso, navegação, confirmação, revisões do editor e transação coordenada |
| 15 | [Cinco passos e proteção ao fechar](15-cinco-passos-e-protecao-ao-fechar.md) | Plano solicitado e fechamento seguro implementado, com confirmação e espera pela gravação |
| 16 | [Gestão da biblioteca implementada](16-gestao-da-biblioteca.md) | Renomeação, movimentação, preservação dos rascunhos e vínculo do editor com o destino |
| 17 | [Busca e tags implementadas](17-busca-e-tags.md) | Consulta textual, metadados, normalização, migração compatível e proteção de rascunhos |
| 18 | [Backup e restauração implementados](18-backup-e-restauracao.md) | Snapshot SQLite, WAL, imagens, manifesto, integridade e restauração em perfil novo |
| 19 | [Imagens e formatação](19-imagens-e-formatacao.md) | Clipboard/drop, estilos, edição e compatibilidade validados no WSL |
| 20 | [Desenvolvimento no WSL](../operacao/wsl/README.md) | Comandos, fontes, perfil separado, testes e continuidade com a proteção Windows ativa |
| 21 | [Realce de código e paletas](21-realce-de-codigo-e-paletas.md) | Diferenciação lexical, recursos dinâmicos, locks entre plataformas e diagnóstico do clipboard Wayland/X11 |
| 22 | [Salvamento automático: especificação aprovada](22-salvamento-automatico-especificacao.md) | Pausa reiniciável, relógio controlado, revisões e oito casos aprovados |
| 23 | [Salvamento automático implementado](23-salvamento-automatico-implementado.md) | Agendamento, revisões, foco, descarte, ciclo de vida e persistência real |
| 24 | [Desfazer/refazer: especificação aprovada](24-desfazer-refazer-especificacao.md) | Histórico de texto/estilos, atalhos, isolamento e treze casos aprovados |
| 25 | [Desfazer/refazer implementado](25-desfazer-refazer-implementado.md) | Pilha nativa, operações de estilos, replay agrupado e integração com autosave |
| 26 | [Identidade e formatação dos cadernos](26-identidade-e-formatacao-dos-cadernos.md) | Hierarquia explícita Espaço → Caderno → Páginas, conceito aceito, especificação e etapas de compatibilidade/TDD |
| 27 | [Atributos de texto implementados](27-atributos-de-texto-implementados.md) | Tamanho, cor e destaque no modelo; intervalos, validação, herança na edição e 353 testes aprovados; integração visual/persistência pendente |
| 28 | [Persistência de atributos: especificação](28-persistencia-de-atributos-especificacao.md) | 21 casos e regras de versões aprovados; histórico RED e contrato de compatibilidade |
| 29 | [Persistência de atributos implementada](29-persistencia-de-atributos-implementada.md) | Versões de conteúdo, leitura consistente, SQLite e backup com atributos; esquema antigo e 374 casos aprovados |
| 30 | [Controles de formatação: especificação](30-controles-de-formatacao-especificacao.md) | 25 casos aprovados e histórico RED da barra, seleção/foco, atributos, limpeza, histórico, autosave e renderização |
| 31 | [Controles de formatação implementados](31-controles-de-formatacao-implementados.md) | Barra compartilhada, snapshots de atributos, recursos de cor, correção de altura, SQLite/Skia e 399 testes aprovados |
| 32 | [Identidade e hierarquia: especificação](32-identidade-e-hierarquia-especificacao.md) | 15 casos aprovados e histórico RED do contexto, renomeações/movimentação, transições e janela compacta |
| 33 | [Identidade e hierarquia implementadas](33-identidade-e-hierarquia-implementadas.md) | Contexto derivado, notificações, composição contínua, nomes longos, editor preservado e 414 testes aprovados |
| 34 | [Alinhamento com a referência visual](34-alinhamento-com-a-referencia-visual.md) | Busca lateral, criação recolhida, cabeçalho único, margem e comandos existentes; correção visual para revisão |
| 35 | [Refino responsivo: especificação](35-refino-responsivo-especificacao.md) | Margem única, painéis recolhíveis, filtros e ações por menu; 12 casos para revisão antes da implementação |
| 36 | [Refino responsivo implementado](36-refino-responsivo-implementado.md) | Marcadores alinhados, painéis recolhíveis, menu Bloco, seleção verde nos três níveis e 426 testes aprovados |
| 37 | [Campos e criação na lateral](37-campos-e-criacao-na-lateral.md) | Campos uniformes e criação no “+” dos cabeçalhos, preservando comandos e Expander existentes |
| 38 | [Fechamento dos cadernos e lixeira](38-fechamento-dos-cadernos-e-lixeira.md) | Estado atual, diagnóstico WSL e regras propostas para exclusão recuperável; implementação pendente |
| 39 | [Lixeira: especificação](39-lixeira-especificacao.md) | 18 fluxos de espaços/cadernos/páginas para revisão; cascatas, restauração, critérios e limites da primeira fatia |
| 40 | [Lixeira: fluxos implementados](40-lixeira-fluxos-implementados.md) | Os 18 aprovados passam; persistência por lote, interface e migração, com correções complementares pendentes |
| 41 | [Lixeira: segurança e compatibilidade](41-lixeira-seguranca-especificacao.md) | Dez casos de migração/backup/legado/autosave: três RED e sete proteções para revisão |
| 42 | [Lixeira: entrega integrada](42-lixeira-entrega-integrada.md) | Fluxos dos três níveis, correções aprovadas, migração/backup/autosave e 454 testes aprovados |
| 43 | [Listas e fechamento do módulo](43-listas-e-fechamento-do-modulo.md) | Lixeira validada no uso, proposta de listas por parágrafo e próximos critérios de fechamento |
| 44 | [Listas: especificação para revisão](44-listas-especificacao.md) | 32 casos em RED, contrato por parágrafo, versão 4 proposta e limites antes da implementação |
| 45 | [Listas implementadas](45-listas-implementadas.md) | Metadados de parágrafo, histórico, Enter, margem visual, conteúdo versão 4 e 486 testes aprovados |
| 46 | [Exportação Markdown: especificação](46-exportacao-markdown-especificacao.md) | Página aberta e imagens relativas; 26 casos para revisão, portabilidade, rascunho e recuperação de falhas |
| 47 | [Exportação e painel implementados](47-exportacao-markdown-e-painel.md) | Snapshot do rascunho, Markdown/imagens, publicação de arquivos, painel offline e 512 testes aprovados |
| 48 | [Início e integração dos módulos](48-inicio-e-integracao-dos-modulos.md) | Proposta da navegação entre Início, Cadernos e Agenda; continuidade da edição, vínculos e etapas |
| 49 | [Início e navegação: especificação](49-inicio-navegacao-especificacao.md) | 17 casos para revisão; editor preservado, autosave oculto, fechamento, backup e compatibilidade |
| 50 | [Início e navegação implementados](50-inicio-e-navegacao-implementados.md) | Barra global, acervo preservado, continuidade da página, autosave e 529 testes aprovados |
| 51 | [Rolagem e seleção nos blocos](51-rolagem-e-selecao-nos-blocos.md) | Roda sobre os editores, geometria do cursor, seleção sem salto e 535 testes aprovados |
| 52 | [Refinamento visual do Início](52-refinamento-visual-do-inicio.md) | Ícones vetoriais, cartões, paleta semântica, contexto real e janela compacta |
| 53 | [Agenda: regras das tarefas](53-agenda-regras-das-tarefas.md) | Especificação aprovada dos 24 casos; horários, estados, categorias, espera e cancelamento |
| 54 | [Agenda: regras implementadas](54-agenda-regras-implementadas.md) | Validação, escrita aguardada, falhas e cancelamento; 101 unitários aprovados, SQLite ainda pendente |
| 55 | [Agenda: especificação de persistência](55-agenda-persistencia-especificacao.md) | 24 casos aprovados para SQLite, migração, consultas e recuperação; histórico RED |
| 56 | [Agenda: SQLite e recuperação](56-agenda-sqlite-e-recuperacao.md) | Sétima migração, repositório, validação e backup; 583 testes aprovados no WSL |
| 57 | [Agenda: especificação do serviço](57-agenda-servico-especificacao.md) | 15 casos aprovados para fachada, composição, isolamento e ciclo de vida dos contextos |
| 58 | [Agenda: serviço implementado](58-agenda-servico-implementado.md) | Contexto por operação e registro na composição; 598 testes aprovados no WSL |
| 59 | [Agenda: formulário em revisão](59-agenda-formulario-especificacao.md) | Especificação aprovada; histórico RED preservado |
| 60 | [Agenda: formulário implementado](60-agenda-formulario-e-navegacao.md) | Lista diária, rascunhos e fechamento coordenado; 632 testes aprovados |
| 61 | [Agenda: tarefas abertas](61-agenda-tarefas-abertas-especificacao.md) | Início sem fim e cadastro em sequência; nove casos em revisão, seis RED e três proteções passando |
| 62 | [Agenda: tarefas abertas implementadas](62-agenda-tarefas-abertas-implementadas.md) | Início sem fim, cadastro em sequência e 640 testes aprovados |
| 63 | [Agenda: formulário e encerramento](63-encerramento-e-refino-da-agenda.md) | Refino visual conferido; 17 casos de encerramento em RED, 640 anteriores aprovados |
| 64 | [Agenda: regras de encerramento implementadas](64-regras-de-encerramento-implementadas.md) | Seleção validada, instante real e seletores refinados; 657 testes aprovados |
| 65 | [Agenda: formulário compacto](65-formulario-compacto-da-agenda.md) | Campos menores, data/horários em linha e 43 casos afetados aprovados |
| 66 | [Agenda: encerramento no SQLite em revisão](66-encerramento-sqlite-especificacao.md) | 22 casos para migração, último encerramento, lote atômico e backup; 21 RED e uma guarda passando |
| 67 | [Agenda: encerramento persistido](67-encerramento-sqlite-implementado.md) | Oitava migração, lote atômico e backup/legados; 679 testes aprovados |
| 68 | [Agenda: serviço de encerramento em revisão](68-servico-de-encerramento-especificacao.md) | 24 casos para candidatas, contexto por operação e composição; 20 RED e quatro proteções passando |
| 69 | [Agenda: serviço de encerramento implementado](69-servico-de-encerramento-implementado.md) | Candidatas, contexto por operação e composição; 703 testes aprovados |
| 70 | [Agenda: fechamento coordenado em revisão](70-fechamento-coordenado-especificacao.md) | Seleção, diálogo e proteção de editores/autosave; 35 casos, 33 RED e duas guardas passando |
| 71 | [Agenda: fechamento coordenado implementado](71-fechamento-coordenado-implementado.md) | Diálogo real, seleção e proteção de rascunhos/autosave; 738 testes aprovados |
| 72 | [Agenda: lixeira em revisão](72-lixeira-da-agenda-especificacao.md) | 31 casos de exclusão lógica, restauração, visibilidade e backup; 27 RED e quatro guardas passando |
| 73 | [Agenda: lixeira persistida](73-lixeira-da-agenda-persistida.md) | Nona migração, exclusão lógica, recuperação e backup; 769 testes aprovados |
| 74 | [Agenda: datas de término em revisão](74-datas-de-termino-especificacao.md) | Término planejado entre dias e instante real informado; 18 casos, oito RED e dez proteções |
| 75 | [Agenda: regras de término implementadas](75-datas-de-termino-regras-implementadas.md) | Datas planejadas entre dias e instante real encaminhado; 787 testes aprovados; armazenamento/campos pendentes |
| 76 | [Agenda: persistência da data final em revisão](76-data-final-persistencia-especificacao.md) | Décima migração proposta e backup 1; 24 casos, 22 RED e duas proteções |
| 77 | [Agenda: data final persistida](77-data-final-persistida.md) | Décima migração, SQLite e backup 1; 811 testes aprovados; campos visuais pendentes |
| 78 | [Agenda: campos de datas e horários em revisão](78-campos-de-datas-e-horarios-especificacao.md) | Entradas HH:mm, fim planejado e conclusão informada; 33 casos, 31 RED e duas proteções |
| 79 | [Agenda: campos de datas e horários implementados](79-campos-de-datas-e-horarios-implementados.md) | Horários HH:mm, fim planejado e conclusão informada; 844 testes e QA SQLite/Skia |
| 80 | [Agenda: fluxo da lixeira em revisão](80-lixeira-agenda-fluxo-especificacao.md) | Confirmação, rascunhos e restauração; 21 casos, 20 RED e uma guarda |
| 81 | [Agenda: fluxo da lixeira implementado](81-lixeira-agenda-fluxo-implementado.md) | Confirmação, rascunhos e restauração conectados ao ViewModel; 865 testes; tela pendente |
| 82 | [CI: locks por runtime](82-ci-locks-por-runtime.md) | NU1004 reproduzido/corrigido, hashes preservados e 865 testes no WSL; CI remoto pendente |
| 83 | [Agenda: interface da lixeira em revisão](83-lixeira-agenda-interface-especificacao.md) | Botões, confirmação, seleção/restauração e erros; 22 casos, 21 RED e uma guarda |
| 84 | [Agenda: interface da lixeira implementada](84-lixeira-agenda-interface-implementada.md) | Confirmação, seleção, restauração, erros e janela compacta; 887 testes e QA SQLite/Skia |
| 85 | [Semana: consulta por sobreposição em revisão](85-semana-consulta-por-sobreposicao.md) | Contrato adicional, compatibilidade diária e interseção de datas; 25 casos, 24 RED e uma guarda |
| 117 | [Reflexão: SQLite implementado](117-reflexao-sqlite-implementada.md) | UPSERT, FK restritiva, migração 12 e backup; 1.294 testes |
| 116 | [Reflexão: persistência proposta](116-reflexao-sqlite-especificacao.md) | SQLite, migração 12, vínculo e backup formato 1; 33 casos RED |
| 115 | [Reflexão: regras implementadas](115-reflexao-semanal-regras-implementadas.md) | Caso de uso com texto preservado, UTC e cancelamento; 1.261 testes |
| 114 | [Reflexão: regras propostas](114-reflexao-semanal-regras-especificacao.md) | Registro independente por semana, texto preservado e falhas; 25 casos RED |
| 113 | [Ícones das pendências](113-icones-das-pendencias.md) | Ícones por categoria, estados legíveis e alinhamento; 1.236 testes intactos |
| 112 | [Composição inferior implementada](112-pendencias-e-reflexao-visual-implementadas.md) | Cartões lado a lado/empilhados e reflexão em prévia; 1.236 testes |
| 111 | [Composição inferior: especificação](111-composicao-visual-pendencias-e-reflexao.md) | Pendências e reflexão lado a lado; prévia visual transparente; nove casos RED |
| 110 | [Alinhamento ao protótipo](110-alinhamento-com-prototipo-da-retrospectiva.md) | Modos, cartões, navegação, ícones e rótulos das barras; 1.227 testes intactos |
| 109 | [Refino visual do painel](109-refino-visual-da-retrospectiva.md) | Aproximação ao protótipo, ícones, cartões e gráfico; 1.227 testes intactos |
| 108 | [Painel implementado](108-retrospectiva-painel-implementado.md) | Indicadores, gráfico, categorias e pendências; QA amplo/compacto; 1.227 testes |
| 107 | [Tela: especificação](107-retrospectiva-tela-especificacao.md) | Indicadores, séries, categorias, pendências e responsividade; 28 casos RED |
| 106 | [Retrospectiva integrada](106-retrospectiva-integrada-a-agenda.md) | Agenda/App, modos e proteção de rascunhos/saída; 1.199 testes; tela futura |
| 105 | [Integração: especificação](105-retrospectiva-integracao-especificacao.md) | Agenda, rascunhos, saída e inicialização real do App; 22 casos RED |
| 104 | [Carregamento implementado](104-retrospectiva-carregamento-implementado.md) | Coordenação das capturas, publicação conjunta e recuperação; 1.177 testes; integração futura |
| 103 | [Carregamento: especificação](103-retrospectiva-navegacao-especificacao.md) | Capturas atual/anterior, navegação, falhas e cancelamento; 29 casos RED |
| 102 | [Comparação implementada](102-retrospectiva-comparacao-implementada.md) | Comparação pura e resumo em português; 1.148 testes; integração do painel futura |
| 101 | [Comparação: especificação](101-retrospectiva-comparacao-especificacao.md) | Semana anterior, pontos percentuais, dados ausentes e resumo; 33 casos RED |
| 100 | [Serviço de fechamento implementado](100-retrospectiva-servico-implementado.md) | Captura transacional, relógio local, recuperação e composição; 1.115 testes; painel futuro |
| 99 | [Serviço de fechamento: especificação](99-retrospectiva-servico-especificacao.md) | 34 casos RED; captura transacional, relógio local, concorrência, recuperação e composição |
| 98 | [Fechamentos persistidos](98-retrospectiva-persistida.md) | Primeiro fechamento preservado, fuso portátil, migração 11 e backup; 1.081 testes |
| 97 | [Persistência da retrospectiva: especificação](97-retrospectiva-persistencia-especificacao.md) | 33 casos RED; primeiro fechamento preservado, fuso portátil, migração 11 e backup compatível |
| 96 | [Cálculos da retrospectiva implementados](96-retrospectiva-regras-implementadas.md) | Agregação pura, fuso, contagem única e dados sem data/fora; 1.048 testes; persistência futura |
| 95 | [Retrospectiva: regras do fechamento](95-retrospectiva-semanal-regras.md) | 32 casos RED; contagem única, conclusão real, continuidades, fuso e limites históricos |
| 94 | [Inicialização semanal corrigida](94-inicializacao-semanal-corrigida.md) | App recebe leitor/projetor; 1.016 testes e captura do ponto de entrada real |
| 93 | [Semana ausente na inicialização](93-semana-ausente-na-inicializacao.md) | Dois casos RED de App/Opened/MainWindow; dependências semanais ausentes no ponto de entrada |
| 92 | [Tela semanal implementada](92-tela-semanal-implementada.md) | Cartões, estados, filtros, continuidade e formulário preservado; 1.014 testes e QA visual |
| 91 | [Tela semanal: especificação](91-tela-semanal-especificacao.md) | 32 casos RED; controles, cartões, estados, paleta dinâmica e janela compacta |
| 90 | [Integração semanal implementada](90-integracao-semanal-implementada.md) | Leitor/projetor no formulário existente, rascunhos e atualização após mutações; 982 testes |
| 89 | [Integração semanal: especificação](89-integracao-semanal-especificacao.md) | 34 casos RED; navegação, rascunhos, mutações, filtros e símbolos de estado |
| 88 | [Projeção semanal implementada](88-projecao-semanal-implementada.md) | Projeção pura, validação compartilhada, continuidade e filtros; 948 testes; tela pendente |
| 87 | [Semana, filtros e estados: especificação](87-semana-projecao-e-estados-especificacao.md) | 36 casos RED; sete dias, continuidade, filtros e sinais de estado separados da categoria |
| 86 | [Semana: consulta implementada e protótipo](86-semana-consulta-implementada-e-prototipo.md) | Sobreposição com contrato diário preservado; 912 testes e imagem conceitual; tela pendente |

Leia os capítulos na ordem na primeira passagem. Depois, use os links para revisar um assunto enquanto examina o código correspondente. Aprovar testes de uma funcionalidade não significa que persistência, editor e todos os módulos previstos já estejam entregues.

## Como estudar com o projeto

1. Leia a pergunta ou o objetivo do capítulo.
2. Abra os arquivos citados e acompanhe o caminho de uma entrada até seu resultado.
3. Relacione os testes ao comportamento que eles protegem.
4. Explique a decisão com suas próprias palavras e registre suas dúvidas.
5. Consulte as limitações: um exemplo técnico não comprova uma funcionalidade completa.

Os exercícios são opcionais. Responder perguntas, desenhar o fluxo e formular cenários não exige alterar código. Se quiser implementar uma experiência, mantenha-a separada da entrega em andamento e respeite a revisão de testes prevista no CODEX.

## Próximos assuntos da trilha

Estes temas entram quando houver implementação correspondente e ainda não representam capítulos disponíveis:

- Diretório pessoal, inicialização do banco e composição do desktop com EF Core.
- Editor, bindings, comandos e estados da interface.
- Anexos, integridade dos arquivos, backup e restauração.
- Agenda, recorrências e separação entre planejamento e execução.
- Assistente local, limites de ferramentas e avaliação de respostas.
- Machine Learning aplicado ao Trama, conjuntos de avaliação e eventual ajuste de modelos.

## Convenção para novos capítulos

Nomear os arquivos como `NN-assunto.md` e adicionar cada material à tabela acima. Explicar objetivo, conceitos, arquivos reais, fluxo, evidências de teste, limites e perguntas de revisão. Diferenciar código existente, proposta e evolução futura.

Não copiar resultados de testes de uma etapa anterior como se fossem verificação da versão atual. Preferir referências ao código e aos relatórios da entrega, preservando a distinção entre aprendizado e comprovação de funcionamento.
