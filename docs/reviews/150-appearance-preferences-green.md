# Aparência · armazenamento das preferências

Os 12 casos e o contrato foram aprovados após o [RED](149-appearance-preferences-red.md). O protótipo visual básico também foi aprovado. A seção de opções avançadas responde ao pedido de ampliar as cores editáveis e será especificada antes da integração.

LocalAppearancePreferences armazena quatro cores RGB por perfil em appearance.json. A gravação valida os valores e usa substituição após escrever o arquivo temporário completo. Um perfil sem preferência válida volta ao padrão. Restaurar preserva o banco e os outros arquivos. A integração com a interface e os valores avançados entram na próxima entrega.

Build Release, formatação, os 12 testes focados e a suíte completa passaram no WSL. A suíte tem 1.407 aprovações, com 224 testes unitários e 1.183 de integração. O hash do arquivo de testes aprovado permanece idêntico. A execução usou perfis temporários. O Verify remoto desta alteração fica pendente do commit e push.
