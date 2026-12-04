# Aparência · especificação do editor

A edição usa um rascunho. A prévia combina as cores fornecidas com os padrões e muda a cada rascunho válido. Um código RGB incompleto conserva a última prévia válida e desabilita Aplicar. A tela principal mantém a paleta salva até a aplicação ser concluída.

Aplicar grava as escolhas básicas e avançadas e desabilita a ação enquanto a gravação está em curso. Após falha de escrita, o rascunho permanece disponível para tentar novamente. Cancelar volta à seleção anterior sem gravar. Restaurar padrão apenas muda a prévia. Aplicar nesse ponto remove as preferências do perfil. Se o usuário editar uma cor depois de restaurar, Aplicar salva o novo rascunho. Uma falha de leitura deixa a prévia padrão disponível e apresenta um erro.

Os 12 casos usam um armazenamento fictício controlado. Build Release e formatação passaram no WSL. Todos os casos novos falharam na asserção que procura o modelo da tela, antes das verificações de comportamento. Os 27 casos existentes de armazenamento permaneceram verdes. A última suíte completa registrada tem 1.422 testes aprovados.

```sh
dotnet test tests/Trama.IntegrationTests -c Release --no-build --filter 'FullyQualifiedName~AppearanceEditorTests|FullyQualifiedName~AppearancePreferencesTests'
```

A próxima entrega implementa o estado do diálogo conforme os testes. A ligação com os controles Avalonia e com os recursos de cor da janela será validada separadamente. A aprovação dos testes precede a implementação, conforme o [CODEX §9](../../CODEX.md#9-tdd-com-revisão-humana-obrigatória).
