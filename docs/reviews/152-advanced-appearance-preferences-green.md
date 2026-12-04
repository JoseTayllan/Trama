# Aparência · armazenamento das cores avançadas

O responsável aprovou os 15 casos e a extensão opcional do contrato. A gravação conserva as oito escolhas avançadas quando fornecidas, normaliza a escrita hexadecimal e preserva os campos omitidos para que a interface use os padrões. Uma escolha inválida cancela a gravação antes de substituir o arquivo. Um arquivo com cor inválida retorna à paleta padrão, conforme os casos aprovados.

O adaptador ainda lê os arquivos de quatro cores. Limpar uma escolha avançada conserva as outras, e restaurar a paleta elimina o arquivo completo de preferências. O padrão de gravação e a separação por perfil foram reaproveitados.

Build Release e formatação passaram no WSL. Os 27 casos de Aparência passaram com os arquivos de teste preservados byte a byte. A suíte completa passou com 1.422 testes, sendo 224 unitários e 1.198 de integração. A execução usou perfis temporários.

A próxima entrega especifica a prévia e a interação do diálogo. O Verify do GitHub depende do commit e push pelo responsável. [Especificação RED](151-advanced-appearance-preferences-red.md)
