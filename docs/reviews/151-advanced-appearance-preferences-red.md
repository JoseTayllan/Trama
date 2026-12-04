# Aparência · testes das cores avançadas

O protótipo separa as quatro opções básicas daquelas de lateral, campos, bordas, texto secundário, papel e margem do caderno, sucesso e erro. O contrato acrescenta o objeto opcional Advanced ao registro existente. Cada campo avançado omitido continuará usando o valor padrão quando a aplicação montar a paleta. Um arquivo com as quatro cores continua válido sem conversão.

A especificação cobre a normalização das oito cores, a gravação de um conjunto parcial, a leitura de arquivos antigos e avançados, a rejeição de cada campo inválido antes de gravar, a recuperação da paleta padrão ao encontrar valor inválido no arquivo, a remoção de uma cor personalizada e a restauração completa.

Build Release e formatação passaram no WSL. Foram executados 27 casos de Aparência. Os 12 básicos passaram intactos. Dos 15 novos, 13 falharam porque o adaptador ainda descarta as cores adicionais e deixa de validá-las. A leitura de um arquivo antigo e a remoção do arquivo no reset passaram. A última suíte completa registrada tem 1.407 testes aprovados.

```sh
dotnet test tests/Trama.IntegrationTests -c Release --no-build --filter FullyQualifiedName~AppearancePreferencesTests
```

A próxima entrega implementa a persistência mantendo os arquivos e a API anteriores. A prévia e as ações Aplicar, Cancelar e Restaurar padrão serão cobertas na especificação do diálogo. O fluxo de [revisão humana](../../CODEX.md#9-tdd-com-revisão-humana-obrigatória) precede a implementação desta etapa.
