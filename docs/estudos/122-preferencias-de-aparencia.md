# Preferências de Aparência

As quatro cores iniciais são fundo, cartões, texto e destaque. O contrato IAppearancePreferences permite ler, salvar e restaurar a configuração de um perfil sem acessar o banco do acervo. A aplicação poderá usar a paleta padrão quando a leitura indicar que não existe uma preferência válida.

A leitura retorna ausência de personalização se o arquivo estiver ausente ou se o JSON ou as cores forem inválidos. Erros de acesso a disco são propagados. O adaptador valida os quatro códigos RGB e normaliza o uso de maiúsculas antes de gravar. A gravação usa um arquivo temporário no mesmo diretório e o publica por substituição depois de fechar o arquivo e conferir o cancelamento. Restaurar exclui apenas appearance.json.

O protótipo básico foi aprovado. O usuário pediu mais opções, e a proposta avançada cobre lateral, campos, bordas, texto secundário, papel e margem do caderno e cores de sucesso e erro. Os valores adicionais são opcionais, e as paletas de quatro cores continuam legíveis. Uma cor avançada omitida indica que a interface deve usar seu padrão. O armazenamento normaliza apenas os valores fornecidos e rejeita um arquivo com RGB inválido. O diálogo, a prévia e a aplicação dos recursos de cor compõem a próxima entrega.

Para estudar, compare gravar diretamente sobre o arquivo de preferências com gravar um arquivo temporário antes de substituí-lo. Em qual ponto o cancelamento ainda consegue preservar a versão anterior?

[Relatório de verificação](../reviews/150-appearance-preferences-green.md)
