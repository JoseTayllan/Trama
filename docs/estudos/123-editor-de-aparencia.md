# Editor de Aparência

O modelo da tela separa o valor gravado, o rascunho e a prévia. O valor gravado só muda quando a gravação termina com sucesso. O rascunho conserva as opções avançadas omitidas. A prévia combina as escolhas com os padrões recebidos da aplicação.

Quando o usuário digita um valor incompleto, o modelo preserva a última prévia válida e informa o formato aceito. Cancelar restaura o rascunho gravado. Restaurar padrão mostra os valores originais. Aplicar após restaurar remove o arquivo de preferências. Editar uma cor depois de restaurar transfere a ação de volta para a gravação normal.

A propriedade IsBusy impede alterações no rascunho e novas gravações enquanto a operação está em curso. Uma falha de acesso conserva o rascunho e exibe uma mensagem. Se a leitura inicial falhar, o usuário vê a prévia padrão e só pode aplicar após uma leitura bem-sucedida, para evitar sobrescrever uma preferência ainda desconhecida.

A próxima etapa conecta os controles e os recursos de cor a esse modelo. Os testes confirmam o comportamento com um armazenamento fictício. A abertura real da janela, o contraste e a restauração de cores nos controles serão verificados na integração.

[Relatório de verificação](../reviews/154-appearance-editor-green.md)
