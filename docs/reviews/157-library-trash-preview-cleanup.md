# Verify Windows · limpeza do teste da lixeira

O Verify falhou no caso de restauração de página em LibraryTrashWorkflowTests. O stack trace aponta para a remoção do perfil temporário, quando o Windows ainda encontrava um arquivo de imagem em uso. Os 224 casos unitários e 1.220 de integração passaram naquela execução.

A fixture já abria uma página com imagem antes de testar a lixeira. Enviar a página à lixeira troca o editor, o que pode tirar a prévia da árvore visual enquanto a leitura cancelada ainda encerra. O descarte síncrono do teste removia o diretório sem aguardar essa leitura. O ajuste aprovado registra as prévias iniciais, reúne as prévias ainda presentes no fim, fecha a janela e aguarda a conclusão das operações antes de apagar os arquivos. Toda asserção permaneceu idêntica.

Build Release, formatação do arquivo alterado, 19 casos focados e a suíte completa de 1.445 casos passaram no WSL. O WSL não reproduziu o bloqueio do Windows antes da alteração. O novo Verify Windows fica pendente do commit e push pelo responsável.

A mudança se limita à limpeza do teste e a este registro. A configuração da CI e o código do aplicativo seguem iguais.
