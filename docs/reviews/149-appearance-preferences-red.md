# Aparência · testes de preferências por perfil

O painel do acervo teve push e Verify confirmados. A próxima entrega prepara o armazenamento das preferências de Aparência. O Trama já usa recursos semânticos do Avalonia para distribuir cores pela interface.

O contrato inicial registra fundo, cartões, texto e destaque. As cores usam `#RRGGBB` em maiúsculas no arquivo `appearance.json` de cada perfil. Se o arquivo estiver ausente ou malformado, a aplicação poderá usar a paleta padrão. A gravação rejeita cores inválidas sem substituir a escolha existente. Restaurar remove a configuração da paleta e conserva os outros dados do perfil. O cancelamento antes de uma operação preserva o arquivo anterior.

A prévia inicialmente fica no diálogo de Aparência. Aplicar grava a seleção e atualiza a interface. Cancelar descarta o rascunho. Restaurar padrão coloca as cores originais na prévia para o usuário conferir antes de Aplicar. Essas ações terão especificação própria.

O build Release e a formatação dos arquivos novos passaram no WSL. Os 12 casos falharam na asserção que procura o adaptador ainda ausente, antes de executar as verificações de armazenamento. A última suíte completa registrada tem 1.395 testes aprovados. O RED executou somente os novos casos, em perfis temporários.

```sh
dotnet test tests/Trama.IntegrationTests -c Release --no-build --filter FullyQualifiedName~AppearancePreferencesTests
```

Na implementação, a gravação deve publicar o arquivo completo de forma atômica e evitar que uma falha corrompa a versão anterior. O ensaio de contraste e o comportamento de Aplicar e Cancelar pertencem à entrega da interface.

A revisão do contrato e dos casos precede a implementação conforme o fluxo da [seção 9 do CODEX](../../CODEX.md#9-tdd-com-revisão-humana-obrigatória).
