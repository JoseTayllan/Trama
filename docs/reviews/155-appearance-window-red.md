# Aparência · testes da janela em RED

Os testes especificam o acesso pela barra principal e o diálogo conforme os protótipos Básico e Avançado. O diálogo deve mostrar todos os controles, manter a prévia isolada durante a edição, impedir Aplicar com RGB inválido e sair por Cancelar sem gravar. Restaurar padrão deve mudar somente a prévia até a confirmação.

Aplicar deve salvar no perfil ativo e atualizar os controles já abertos. Os casos verificam o fundo da janela principal e um campo real da Agenda. O início pelo App deve recuperar a escolha salva e manter outro perfil separado. O diálogo também deve caber em janelas de 860 e 1.440 px de largura, com os três botões acessíveis.

Build Release e formatação passaram no WSL. Foram executados 50 casos de Aparência com perfis fictícios. Os 39 casos de armazenamento e do editor passaram intactos. Dez casos da interface falharam pela ausência da ação Aparência na janela principal. O caso de inicialização falhou porque a janela usou o fundo padrão para o perfil personalizado. A última suíte completa registrada tem 1.434 testes aprovados.

```sh
dotnet test tests/Trama.IntegrationTests -c Release --no-build --filter 'FullyQualifiedName~AppearanceUiTests|FullyQualifiedName~AppearanceEditorTests|FullyQualifiedName~AppearancePreferencesTests'
```

A implementação precisa separar os recursos efetivos por janela e perfil para evitar que a prévia ou outra inicialização alterem uma janela alheia. A conferência estética e de contraste com os protótipos será feita na etapa de integração. A aprovação dos casos precede a implementação conforme o [CODEX §9](../../CODEX.md#9-tdd-com-revisão-humana-obrigatória).
