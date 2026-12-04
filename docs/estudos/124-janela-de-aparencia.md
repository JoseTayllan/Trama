# Janela de Aparência

A ação Aparência fica na barra principal, ao lado de Backup. Em uma janela mais estreita, o ícone permanece disponível com o nome acessível Aparência. O diálogo tem duas abas e uma prévia independente. As quatro escolhas básicas controlam fundo, cartões, texto e destaque. Oito escolhas avançadas controlam lateral, campos, bordas, texto secundário, papel, margem, sucesso e erro.

Ao iniciar, o App resolve o perfil e carrega as preferências daquele diretório. A janela principal recebe um dicionário de recursos local com apenas as substituições necessárias. Os valores padrão vêm da paleta compartilhada do Avalonia. A mesma estratégia na prévia impede que editar um código de cor mude a janela principal. Aplicar grava e retorna a paleta para a janela. Cancelar descarta as alterações. Restaurar padrão muda a prévia até que Aplicar confirme a remoção das preferências.

O texto de um botão preenchido recebe uma cor contrastante com o destaque personalizado. As combinações de fundo e texto do usuário aparecem na prévia para inspeção. O exemplo mostra cartão, campo, papel e margem do caderno e as cores de avisos. Um código hexadecimal incompleto preserva a última prévia válida e mantém Aplicar desabilitado.

Os recursos da janela principal são compartilhados pelas três telas dentro dela. Janelas auxiliares abertas separadamente têm escopo próprio. Os testes conferiram o fundo da janela principal, um campo da Agenda, a abertura em dois perfis e o diálogo em duas larguras.

[Relatório de verificação](../reviews/156-appearance-window-green.md)
